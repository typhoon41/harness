using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.Domain.Contracts;

public interface IWorkspace
{
    /// <summary>Creates the run's worktree on a new branch of the current base branch, or returns the one it already has.</summary>
    Task<Worktree> Prepare(Guid runId, string branch, CancellationToken cancellationToken);

    /// <summary>Runs a configured command in the worktree, without access to any secret.</summary>
    Task<CommandResult> Execute(Worktree worktree, string command, CancellationToken cancellationToken);

    /// <summary>Takes the worktree's commits over for checking and, later, pushing.</summary>
    Task<ChangeSet> Collect(Worktree worktree, CancellationToken cancellationToken);

    /// <summary>
    /// Begins to merge the current base branch into the worktree's branch and leaves the last step, the commit, to the agent.
    /// Returns false when the branch already contains the base branch.
    /// </summary>
    Task<bool> BeginUpdate(Worktree worktree, CancellationToken cancellationToken);

    Task<bool> IsPublished(string branch, CancellationToken cancellationToken);

    Task Push(string branch, string commit, CancellationToken cancellationToken);

    Task Remove(Guid runId, string branch, CancellationToken cancellationToken);
}
