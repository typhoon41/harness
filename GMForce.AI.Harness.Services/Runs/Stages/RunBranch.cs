using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Exceptions;
using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.Services.Runs.Stages;

/// <summary>Gives the run a worktree on a branch that may still change. After a merge, that is a new one.</summary>
public class RunBranch(IWorkspace workspace, RunJournal journal)
{
    public Task<Worktree> Continue(TicketRun run, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(run);
        return run.IsMerged ? StartOver(run, cancellationToken) : workspace.Prepare(run.Id, run.State.Branch, cancellationToken);
    }

    /// <summary>Unpublished work on an earlier text is thrown away. Published work stays, because its pull request is open.</summary>
    public async Task<Worktree> StartOver(TicketRun run, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(run);
        if (run.IsMerged)
        {
            await workspace.Remove(run.Id, run.State.Branch, cancellationToken);
            run.Reopen();
            await journal.Save(run, cancellationToken);
        }

        if (!run.IsPublished)
        {
            await RefuseForeign(run.State.Branch, cancellationToken);
            await workspace.Remove(run.Id, run.State.Branch, cancellationToken);
        }

        return await workspace.Prepare(run.Id, run.State.Branch, cancellationToken);
    }

    private async Task RefuseForeign(string branch, CancellationToken cancellationToken)
    {
        if (await workspace.IsPublished(branch, cancellationToken))
        {
            throw new RunFailedException($"The branch '{branch}' already exists in the remote repository. Merge or delete it, then retry.");
        }
    }
}
