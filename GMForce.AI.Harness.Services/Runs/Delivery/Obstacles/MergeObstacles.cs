using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Services.Runs.Outcomes;

namespace GMForce.AI.Harness.Services.Runs.Delivery.Obstacles;

/// <summary>Asks one after another. Each may rely on the ones before it, so the order counts.</summary>
public class MergeObstacles(UnwantedChange unwanted, UnreviewedCommit unreviewed, OutdatedBranch outdated, OpenCheck open)
{
    private readonly IMergeObstacle[] _inOrder = [unwanted, unreviewed, outdated, open];

    public async Task<StageOutcome?> First(TicketRun run, PullRequestStatus status, CancellationToken cancellationToken)
    {
        foreach (var obstacle in _inOrder)
        {
            if (await obstacle.Find(run, status, cancellationToken) is { } found)
            {
                return found;
            }
        }

        return null;
    }
}
