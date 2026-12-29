using System.Text.Json;
using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Infrastructure.Tickets;

namespace GMForce.AI.Harness.Infrastructure.Jira;

public class JiraTicketSource(JiraClient client, IssueComments comments, JiraSettings settings, TicketSettings tickets) : ITicketSource
{
    public async Task<IReadOnlyList<Ticket>> Flagged(CancellationToken cancellationToken)
    {
        await client.ConfirmToken(cancellationToken);
        List<Ticket> result = [];
        // The search can lag behind the issues, so every ticket is read and checked again.
        foreach (var key in await Search(cancellationToken))
        {
            if (await Find(key, cancellationToken) is { IsFlagged: true } ticket)
            {
                result.Add(ticket);
            }
        }
        return result;
    }

    public async Task<Ticket?> Find(string ticketId, CancellationToken cancellationToken) =>
        await Read(ticketId, cancellationToken) is { } issue
            ? issue.ToTicket(await comments.Read(ticketId, cancellationToken))
            : null;

    public Task Comment(string ticketId, string key, string markdown, CancellationToken cancellationToken) =>
        comments.Add(ticketId, key, markdown, cancellationToken);

    public async Task<IReadOnlyList<Remark>> RemarksAfter(string ticketId, string key, CancellationToken cancellationToken) =>
        (await comments.Read(ticketId, cancellationToken)).RemarksAfter(key);

    public async Task RemoveFlag(string ticketId, CancellationToken cancellationToken)
    {
        if (await Read(ticketId, cancellationToken) is { } issue && issue.ReadyLabels() is { Count: > 0 } labels)
        {
            var update = new { labels = labels.Select(label => new { remove = label }) };
            await client.Put($"issue/{Uri.EscapeDataString(ticketId)}", new { update }, cancellationToken);
        }
    }

    private async Task<IReadOnlyList<string>> Search(CancellationToken cancellationToken)
    {
        // Only Jira knows the order of its priorities. The most urgent one counts as the highest.
        var query = $"project = {Quoted(settings.Project)} AND labels = {Quoted(tickets.ReadyLabel)} ORDER BY priority DESC, created ASC";
        List<string> result = [];
        var next = "";
        while (next is not null)
        {
            var page = await client.Get($"search/jql?jql={Uri.EscapeDataString(query)}&fields=summary&maxResults=100{next}", cancellationToken)
                ?? throw new InvalidOperationException($"There is no Jira at '{settings.ApiUrl ?? settings.Url}'.");
            result.AddRange(page.GetProperty("issues").EnumerateArray().Select(issue => issue.GetProperty("key").ToString()));
            next = page.TryGetProperty("nextPageToken", out var token) && token.ValueKind == JsonValueKind.String
                ? $"&nextPageToken={Uri.EscapeDataString(token.ToString())}"
                : null;
        }
        return result;
    }

    private async Task<Issue?> Read(string key, CancellationToken cancellationToken)
    {
        string[] fields = ["summary", "status", "labels", "priority", .. settings.TextFields];
        var address = $"issue/{Uri.EscapeDataString(key)}?fields={Uri.EscapeDataString(string.Join(',', fields))}&expand=renderedFields,names";
        return await client.Get(address, cancellationToken) is { } content ? new Issue(content, settings, tickets) : null;
    }

    private static string Quoted(string value) =>
        $"\"{value.Replace("\\", "\\\\", StringComparison.Ordinal).Replace("\"", "\\\"", StringComparison.Ordinal)}\"";
}
