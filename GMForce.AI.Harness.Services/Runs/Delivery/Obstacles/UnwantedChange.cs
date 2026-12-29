using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Services.Runs.Outcomes;

namespace GMForce.AI.Harness.Services.Runs.Delivery.Obstacles;

/// <summary>Nobody wants the ticket any more, or its text now asks for something else.</summary>
public class UnwantedChange(ITicketSource tickets) : IMergeObstacle
{
    public async Task<StageOutcome?> Find(TicketRun run, PullRequestStatus status, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(run);
        if (await tickets.Find(run.State.Ticket.Id, cancellationToken) is not { IsFlagged: true } ticket)
        {
            return Withdraw.Unflagged(run);
        }

        return ticket.Fingerprint() == run.State.Fingerprint ? null : new Restart();
    }
}
