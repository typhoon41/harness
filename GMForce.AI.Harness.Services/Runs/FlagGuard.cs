using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.Services.Runs;

/// <summary>Asks the ticket source again before every step, so removing the flag stops the work.</summary>
public class FlagGuard(ITicketSource tickets, TimeProvider clock)
{
    /// <summary>Returns the ticket as it is now, or cancels the run and returns null when nobody vouches for it any more.</summary>
    public async Task<Ticket?> Confirm(TicketRun run, CancellationToken cancellationToken)
    {
        if (await tickets.Find(run.State.Ticket.Id, cancellationToken) is { IsFlagged: true } ticket)
        {
            return ticket;
        }

        run.Cancel("The ticket is no longer flagged as ready.", null, clock.GetUtcNow());
        return null;
    }
}
