using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Services.Runs.Outcomes;

namespace GMForce.AI.Harness.Services.Runs.Delivery.Obstacles;

/// <summary>One reason not to merge an accepted change yet.</summary>
public interface IMergeObstacle
{
    /// <summary>Returns what has to happen instead, or null when this reason does not apply.</summary>
    Task<StageOutcome?> Find(TicketRun run, PullRequestStatus status, CancellationToken cancellationToken);
}
