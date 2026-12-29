using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Services.Runs.Outcomes;

namespace GMForce.AI.Harness.Services.Runs.Delivery.Obstacles;

/// <summary>Other work was merged meanwhile. The harness begins to merge it in, and the coding agent solves the conflicts.</summary>
public class OutdatedBranch(IWorkspace workspace, ITemplateLibrary templates, MergeRepair repair, Patience patience) : IMergeObstacle
{
    public async Task<StageOutcome?> Find(TicketRun run, PullRequestStatus status, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(run);
        ArgumentNullException.ThrowIfNull(status);
        if (!status.IsOutdated)
        {
            return null;
        }

        var worktree = await workspace.Prepare(run.Id, run.State.Branch, cancellationToken);
        if (!await workspace.BeginUpdate(worktree, cancellationToken))
        {
            return patience.WaitFor(run, "the pull request to notice that its branch is up to date");
        }

        run.ForgetReviewedCommit();
        return repair.Order(run, "The base branch has changed, so the change cannot be merged as it is.",
            templates.Render("outdated", new Dictionary<string, string>
            {
                ["base"] = worktree.Base,
                ["reference"] = run.State.Ticket.Reference
            }));
    }
}
