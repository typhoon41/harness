namespace GMForce.AI.Harness.Domain.Models;

/// <param name="IsOpen">False once it is merged, or closed without that.</param>
/// <param name="Head">The newest commit of its branch.</param>
/// <param name="MergeCommit">The commit in the base branch. Null when it is not merged.</param>
/// <param name="IsOutdated">True when it can be merged only after the base branch was merged into it.</param>
public record PullRequestStatus(bool IsOpen, string Head, string? MergeCommit, bool IsOutdated);
