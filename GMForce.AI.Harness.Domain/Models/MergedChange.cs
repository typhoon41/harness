namespace GMForce.AI.Harness.Domain.Models;

/// <param name="Branch">The branch it came from, which gets no more commits.</param>
/// <param name="Commit">The commit that brought it into the base branch.</param>
public record MergedChange(Uri PullRequest, string Branch, string Commit);
