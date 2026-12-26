using System.Text.Json;
using GMForce.AI.Harness.Infrastructure.Tickets;

namespace GMForce.AI.Harness.Infrastructure.Jira;

public class IssueComments(JiraClient client)
{
    /// <summary>Comments of people, oldest first.</summary>
    public async Task<IReadOnlyList<TicketComment>> Written(string key, CancellationToken cancellationToken) =>
        [.. (await All(key, cancellationToken)).Where(comment => comment.IsFromPerson())];

    public async Task Add(string issue, string key, string markdown, CancellationToken cancellationToken)
    {
        if ((await All(issue, cancellationToken)).Any(comment => comment.Carries(key)))
        {
            return;
        }
        var body = JiraDocument.From($"{markdown}\n\n{TicketComment.SignatureFor(key)}");
        await client.Post(AddressOf(issue), new { body }, cancellationToken);
    }

    private async Task<IReadOnlyList<TicketComment>> All(string issue, CancellationToken cancellationToken)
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
                return result;
            }
        }
    }

    private static string AddressOf(string issue) => $"issue/{Uri.EscapeDataString(issue)}/comment";

    private static TicketComment Read(JsonElement comment) => new(
        comment.TryGetProperty("author", out var author) && author.TryGetProperty("displayName", out var name) ? name.ToString() : "unknown",
        comment.GetProperty("renderedBody").ToString());
}
