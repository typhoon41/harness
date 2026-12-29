using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Services.Decisions;
using GMForce.AI.Harness.Services.Humans;
using GMForce.AI.Harness.Services.Runs.Outcomes;

namespace GMForce.AI.Harness.Services.Runs.Delivery.Obstacles;

/// <summary>Somebody else has pushed to the branch.</summary>
public class UnreviewedCommit(HumanGate gate) : IMergeObstacle
{
    public Task<StageOutcome?> Find(TicketRun run, PullRequestStatus status, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(run);
        ArgumentNullException.ThrowIfNull(status);
        var reason = $"The branch has the commit {status.Head}, which no agent has reviewed. Merge the pull request yourself if you want it.";
        return Task.FromResult<StageOutcome?>(status.Head == run.State.PublishedCommit
            ? null
            : gate.Ask(run, Decision.Harness, reason, run.State.Stage));
    }
}
