using System.Text.Json;
using Markdig;

namespace GMForce.AI.Harness.Infrastructure.AzureBoards;

/// <summary>Reads and writes comments. Each one the harness writes ends with its key, so it is recognised later.</summary>
public class WorkItemComments(AzureBoardsClient client)
{
    private const string Version = "api-version=7.1-preview.4";
    private const string Signature = "harness:";
    private static readonly MarkdownPipeline Pipeline = new MarkdownPipelineBuilder().DisableHtml().Build();

    /// <summary>Comments of people, oldest first. The harness's own are left out, so they never change the ticket's text.</summary>
    public async Task<IReadOnlyList<WorkItemComment>> Written(string ticketId, CancellationToken cancellationToken) =>
        [.. (await All(ticketId, cancellationToken)).Where(comment => !comment.Text.Contains(Signature, StringComparison.Ordinal))];

    public async Task Add(string ticketId, string key, string markdown, CancellationToken cancellationToken)
    {
        var existing = await All(ticketId, cancellationToken);
        if (existing.Any(comment => comment.Text.Contains($"{Signature}{key}", StringComparison.Ordinal)))
        {
            return;
        }
        var text = $"{Markdown.ToHtml(markdown, Pipeline)}<p><small>{Signature}{key}</small></p>";
        // A ticket that was deleted has nobody left to tell.
        _ = await client.Post($"workItems/{ticketId}/comments?{Version}", new { text }, cancellationToken);
    }

    private async Task<IReadOnlyList<WorkItemComment>> All(string ticketId, CancellationToken cancellationToken)
    {
        List<WorkItemComment> result = [];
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

    private static WorkItemComment Read(JsonElement comment) => new(
        comment.TryGetProperty("createdBy", out var author) && author.TryGetProperty("displayName", out var name) ? name.ToString() : "unknown",
        comment.GetProperty("text").ToString());
}
