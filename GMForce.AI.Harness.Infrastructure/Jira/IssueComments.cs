using System.Text.Json;
using GMForce.AI.Harness.Infrastructure.Tickets;

namespace GMForce.AI.Harness.Infrastructure.Jira;

public class IssueComments(JiraClient client)
{
    public async Task Add(string issue, string key, string markdown, CancellationToken cancellationToken)
    {
        if ((await Read(issue, cancellationToken)).Has(key))
        {
            return;
        }
        var body = JiraDocument.From($"{markdown}\n\n{TicketComment.SignatureFor(key)}");
        await client.Post(AddressOf(issue), new { body }, cancellationToken);
    }

    public async Task<CommentThread> Read(string issue, CancellationToken cancellationToken)
    {
        List<TicketComment> result = [];
        while (true)
        {
            var page = await client.Get(
                $"{AddressOf(issue)}?startAt={result.Count}&maxResults=100&orderBy=created&expand=renderedBody", cancellationToken);
            TicketComment[] found = page is { } content ? [.. content.GetProperty("comments").EnumerateArray().Select(Read)] : [];
            result.AddRange(found);
            if (found.Length == 0 || result.Count >= page?.GetProperty("total").GetInt32())
            {
                return new CommentThread(result);
            }
        }
    }

    private static string AddressOf(string issue) => $"issue/{Uri.EscapeDataString(issue)}/comment";

    private static TicketComment Read(JsonElement comment) =>
        new(Author(comment, "displayName"), Author(comment, "accountId"), comment.GetProperty("renderedBody").ToString());

    private static string Author(JsonElement comment, string property) =>
        comment.TryGetProperty("author", out var author) && author.TryGetProperty(property, out var value) ? value.ToString() : "unknown";
}
