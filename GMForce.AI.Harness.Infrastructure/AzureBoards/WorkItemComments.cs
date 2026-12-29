using System.Text.Json;
using GMForce.AI.Harness.Infrastructure.Tickets;
using Markdig;

namespace GMForce.AI.Harness.Infrastructure.AzureBoards;

public class WorkItemComments(AzureBoardsClient client)
{
    private const string Version = "api-version=7.1-preview.4";
    private static readonly MarkdownPipeline Pipeline = new MarkdownPipelineBuilder().DisableHtml().Build();

    public async Task Add(string ticketId, string key, string markdown, CancellationToken cancellationToken)
    {
        if ((await Read(ticketId, cancellationToken)).Has(key))
        {
            return;
        }
        var text = $"{Markdown.ToHtml(markdown, Pipeline)}<p><small>{TicketComment.SignatureFor(key)}</small></p>";
        // A ticket that was deleted has nobody left to tell.
        _ = await client.Post($"workItems/{ticketId}/comments?{Version}", new { text }, cancellationToken);
    }

    public async Task<CommentThread> Read(string ticketId, CancellationToken cancellationToken)
    {
        List<TicketComment> result = [];
        var next = "";
        while (next is not null)
        {
            var page = await client.Get($"workItems/{ticketId}/comments?order=asc&$top=200{next}&{Version}", cancellationToken);
            result.AddRange(page is { } found ? found.GetProperty("comments").EnumerateArray().Select(Read) : []);
            next = page is { } current && current.TryGetProperty("continuationToken", out var token) && token.ValueKind == JsonValueKind.String
                ? $"&continuationToken={Uri.EscapeDataString(token.ToString())}"
                : null;
        }
        return new CommentThread(result);
    }

    private static TicketComment Read(JsonElement comment) =>
        new(Creator(comment, "displayName"), Creator(comment, "uniqueName"), comment.GetProperty("text").ToString());

    private static string Creator(JsonElement comment, string property) =>
        comment.TryGetProperty("createdBy", out var creator) && creator.TryGetProperty(property, out var value) ? value.ToString() : "unknown";
}
