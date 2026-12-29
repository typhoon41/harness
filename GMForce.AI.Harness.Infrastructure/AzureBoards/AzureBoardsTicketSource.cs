using System.Globalization;
using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Infrastructure.Tickets;

namespace GMForce.AI.Harness.Infrastructure.AzureBoards;

public class AzureBoardsTicketSource(
    AzureBoardsClient client,
    WorkItemComments comments,
    AzureBoardsSettings settings,
    TicketSettings tickets) : ITicketSource
{
    private const string Version = "api-version=7.1";
    private const int MostRemovals = 5;

    public async Task<IReadOnlyList<Ticket>> Flagged(CancellationToken cancellationToken)
    {
        // The tag operator also finds longer tags that contain the words, so every ticket is checked again below.
        var query = $"""
            SELECT [System.Id] FROM WorkItems
            WHERE [System.TeamProject] = @project AND [System.Tags] CONTAINS '{tickets.ReadyLabel.Replace("'", "''", StringComparison.Ordinal)}'
            ORDER BY [System.CreatedDate]
            """;
        var answer = await client.Post($"wiql?{Version}", new { query }, cancellationToken)
            ?? throw new InvalidOperationException($"Azure Boards does not know the project '{settings.Project}'.");
        List<Ticket> result = [];
        foreach (var found in answer.GetProperty("workItems").EnumerateArray())
        {
            if (await Find(found.GetProperty("id").ToString(), cancellationToken) is { IsFlagged: true } ticket)
            {
                result.Add(ticket);
            }
        }
        return [.. result.OrderBy(Urgency)];
    }

    public async Task<Ticket?> Find(string ticketId, CancellationToken cancellationToken) =>
        await Read(ticketId, cancellationToken) is { } item
            ? item.ToTicket(await comments.Read(ticketId, cancellationToken))
            : null;

    public Task Comment(string ticketId, string key, string markdown, CancellationToken cancellationToken) =>
        comments.Add(ticketId, key, markdown, cancellationToken);

    public async Task<IReadOnlyList<Remark>> RemarksAfter(string ticketId, string key, CancellationToken cancellationToken) =>
        (await comments.Read(ticketId, cancellationToken)).RemarksAfter(key);

    public async Task RemoveFlag(string ticketId, CancellationToken cancellationToken)
    {
        for (var removal = 0; removal < MostRemovals; removal++)
        {
            if (await Read(ticketId, cancellationToken) is not { } item || !item.HasTag() || await Untag(item, cancellationToken))
            {
                return;
            }
        }
        throw new InvalidOperationException($"The flag could not be removed from ticket {ticketId}, because it keeps changing.");
    }

    /// <summary>1 is the most urgent. A query would put the work items without a priority before it.</summary>
    private static int Urgency(Ticket ticket) =>
        int.TryParse(ticket.Priority, CultureInfo.InvariantCulture, out var priority) ? priority : int.MaxValue;

    private async Task<bool> Untag(WorkItem item, CancellationToken cancellationToken) =>
        await client.Patch($"workitems/{item.Id}?{Version}", new object[]
        {
            new { op = "test", path = "/rev", value = item.Revision },
            new { op = "replace", path = "/fields/System.Tags", value = item.TagsWithoutFlag() }
        }, cancellationToken) is not null;

    private async Task<WorkItem?> Read(string ticketId, CancellationToken cancellationToken) =>
        await client.Get($"workitems/{ticketId}?{Version}", cancellationToken) is { } content ? new WorkItem(content, settings, tickets) : null;
}
