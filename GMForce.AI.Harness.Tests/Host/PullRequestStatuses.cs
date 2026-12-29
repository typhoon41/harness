using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.Tests.Host;

/// <summary>What the page of a pull request can say.</summary>
internal static class PullRequestStatuses
{
    /// <summary>The commit in the base branch.</summary>
    public const string MergeCommit = "abcdef0000";

    public static PullRequestStatus Open => new(true, ChangeSets.Head, null, false);

    public static PullRequestStatus Outdated => Open with { IsOutdated = true };

    public static PullRequestStatus PushedByStranger => Open with { Head = "5555555555" };

    public static PullRequestStatus Closed => Open with { IsOpen = false };

    public static PullRequestStatus Merged => Closed with { MergeCommit = MergeCommit };
}
