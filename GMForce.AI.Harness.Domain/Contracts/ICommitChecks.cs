using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.Domain.Contracts;

/// <summary>What the build server has reported about commits.</summary>
public interface ICommitChecks
{
    /// <summary>The latest result of each check. A check that has not started yet is missing.</summary>
    Task<IReadOnlyList<CommitCheck>> ReportedFor(string commit, CancellationToken cancellationToken);

    /// <summary>The commits that the base branch got after this one, newest first. The oldest can be missing when there are hundreds.</summary>
    Task<IReadOnlyList<string>> CommitsAfter(string commit, CancellationToken cancellationToken);
}
