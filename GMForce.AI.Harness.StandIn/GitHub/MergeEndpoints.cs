using System.Text.Json.Nodes;

namespace GMForce.AI.Harness.StandIn.GitHub;

/// <summary>What GitHub tells about commits, and how it merges.</summary>
internal static class MergeEndpoints
{
    public static void MapMerges(this IEndpointRouteBuilder repository)
    {
        _ = repository.MapGet("/pulls/{number:int}", (int number, PullRequests pullRequests, RemoteRepository remote) =>
            ToResponse(pullRequests.Find(number), remote));
        _ = repository.MapPut("/pulls/{number:int}/merge", (int number, JsonObject wanted, PullRequests pullRequests) =>
            pullRequests.Merge(number, wanted["sha"]?.ToString() ?? "") is { } commit
                ? Results.Ok(new { sha = commit, merged = true })
                : Results.Json(new { message = "Pull Request is not mergeable" }, statusCode: StatusCodes.Status405MethodNotAllowed));
        _ = repository.MapGet("/commits/{commit}/check-runs", (string commit, BuildServer builds) => builds.ChecksOf(commit));
        _ = repository.MapGet("/commits/{commit}/status", (string commit, BuildServer builds) => builds.StatusOf(commit));
        _ = repository.MapGet("/compare/{older}...{newer}", (string older, string newer, RemoteRepository remote) =>
            new { commits = remote.Between(older, newer).Select(commit => new { sha = commit }) });
    }

    private static object ToResponse(PlayedPullRequest pullRequest, RemoteRepository remote) => new
    {
        state = pullRequest.MergeCommit is null ? "open" : "closed",
        merged = pullRequest.MergeCommit is not null,
        merge_commit_sha = pullRequest.MergeCommit,
        mergeable_state = remote.CanMerge(pullRequest.Head) ? "clean" : "dirty",
        head = new { sha = remote.TipOf(pullRequest.Head) }
    };
}
