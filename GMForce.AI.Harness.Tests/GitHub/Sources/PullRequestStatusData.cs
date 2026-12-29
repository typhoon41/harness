using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.Tests.GitHub.Sources;

/// <param name="MergeableState">GitHub's word for whether the pull request can be merged now.</param>
internal sealed record PullRequestStatusData(string State, bool Merged, string MergeableState, PullRequestStatus Expected);
