using System.Text.Json;
using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Services.Settings;

namespace GMForce.AI.Harness.GitHub;

public class GitHubPullRequests(GitHubClient client, HarnessSettings harness) : IPullRequests
{
    public async Task<Uri> Open(string branch, string title, string body, CancellationToken cancellationToken) =>
        await Existing(branch, cancellationToken)
        ?? Address(await client.Send(HttpMethod.Post, "pulls",
            new { title, body, head = branch, @base = harness.Repository.BaseBranch, draft = false }, cancellationToken));

    public Task Describe(Uri pullRequest, string title, string body, CancellationToken cancellationToken) =>
        client.Send(HttpMethod.Patch, $"pulls/{Number(pullRequest)}", new { title, body }, cancellationToken);

    public async Task Comment(Uri pullRequest, string key, string markdown, CancellationToken cancellationToken)
    {
        var signature = new CommentSignature(key);
        if (!(await Comments(pullRequest, cancellationToken)).Any(signature.IsUnder))
        {
            _ = await client.Send(HttpMethod.Post, CommentsOf(pullRequest), new { body = signature.PutUnder(markdown) }, cancellationToken);
        }
    }

    /// <summary>People write comments, review the pull request as a whole, or comment on single lines. All of it counts.</summary>
    public async Task<IReadOnlyList<Remark>> RemarksAfter(Uri pullRequest, string key, CancellationToken cancellationToken)
    {
        var comments = await Comments(pullRequest, cancellationToken);
        if (comments.FirstOrDefault(new CommentSignature(key).IsUnder) is not { } question)
        {
            return [];
        }

        var reviews = await client.List($"pulls/{Number(pullRequest)}/reviews", cancellationToken);
        var lines = await client.List($"pulls/{Number(pullRequest)}/comments", cancellationToken);
        return
        [
            .. comments.Where(comment => !CommentSignature.IsUnderAny(comment))
                .Concat(reviews.Select(PostedText.OfReview))
                .Concat(lines.Select(PostedText.OfLine))
                .Where(text => text.Time >= question.Time && text.Content.Length > 0)
                .OrderBy(text => text.Time)
                .Select(text => new Remark(text.Account, text.Content))
        ];
    }

    private async Task<Uri?> Existing(string branch, CancellationToken cancellationToken)
    {
        var address = $"pulls?state=open&head={Uri.EscapeDataString($"{client.Owner}:{branch}")}";
        var open = await client.Send(HttpMethod.Get, address, null, cancellationToken);
        return open.EnumerateArray().Select(Address).FirstOrDefault();
    }

    private async Task<IReadOnlyList<PostedText>> Comments(Uri pullRequest, CancellationToken cancellationToken) =>
        [.. (await client.List(CommentsOf(pullRequest), cancellationToken)).Select(PostedText.OfComment)];

    /// <summary>GitHub keeps the comments on a pull request with those on issues.</summary>
    private static string CommentsOf(Uri pullRequest) => $"issues/{Number(pullRequest)}/comments";

    private static string Number(Uri pullRequest) => pullRequest.Segments[^1].Trim('/');

    private static Uri Address(JsonElement pullRequest) => new(pullRequest.GetProperty("html_url").ToString());
}
