using System.Text.Json;
using GMForce.AI.Harness.Infrastructure.Tickets;
using Markdig;

namespace GMForce.AI.Harness.Infrastructure.AzureBoards;

public class WorkItemComments(AzureBoardsClient client)
{
    private const string Version = "api-version=7.1-preview.4";
    private static readonly MarkdownPipeline Pipeline = new MarkdownPipelineBuilder().DisableHtml().Build();

    /// <summary>Comments of people, oldest first.</summary>
    public async Task<IReadOnlyList<TicketComment>> Written(string ticketId, CancellationToken cancellationToken) =>
        [.. (await All(ticketId, cancellationToken)).Where(comment => comment.IsFromPerson())];

    public async Task Add(string ticketId, string key, string markdown, CancellationToken cancellationToken)
    {
        if ((await All(ticketId, cancellationToken)).Any(comment => comment.Carries(key)))
        {
            return;
        }
        var text = $"{Markdown.ToHtml(markdown, Pipeline)}<p><small>{TicketComment.SignatureFor(key)}</small></p>";
        // A ticket that was deleted has nobody left to tell.
        _ = await client.Post($"workItems/{ticketId}/comments?{Version}", new { text }, cancellationToken);
    }

    private async Task<IReadOnlyList<TicketComment>> All(string ticketId, CancellationToken cancellationToken)
    {
        List<TicketComment> result = [];
        string? next = "";
        while (next is not null)
        {
            var page = await client.Get($"workItems/{ticketId}/comments?order=asc&$top=200{next}&{Version}", cancellationToken);
            result.AddRange(page is { } found ? found.GetProperty("comments").EnumerateArray().Select(Read) : []);
            next = page is { } current && current.TryGetProperty("continuationToken", out var token) && token.ValueKind == JsonValueKind.String
                ? $"&continuationToken={Uri.EscapeDataString(token.ToString())}"
                : null;
        }
        return result;
    }

    private static TicketComment Read(JsonElement comment) => new(
        comment.TryGetProperty("createdBy", out var author) && author.TryGetProperty("displayName", out var name) ? name.ToString() : "unknown",
        comment.GetProperty("text").ToString());
}
