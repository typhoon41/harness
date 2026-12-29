using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.Services.Pickup;

/// <summary>Finds the tickets that may be taken. Nothing else on the board is ever looked at.</summary>
public class TicketCandidates(ITicketSource tickets, ITicketRunRetrievalRepository runs, INoticeRetrievalRepository notices)
{
    /// <summary>The most urgent one first.</summary>
    public async Task<IReadOnlyList<Ticket>> Read(CancellationToken cancellationToken)
    {
        List<Ticket> result = [];
        foreach (var ticket in await tickets.Flagged(cancellationToken))
        {
            if (ticket.IsFlagged && await IsNew(ticket, cancellationToken))
            {
                result.Add(ticket);
            }
        }

        return result;
    }

    /// <summary>A ticket that came back flagged again gets a new run, but only once its old notice has removed the flag.</summary>
    private async Task<bool> IsNew(Ticket ticket, CancellationToken cancellationToken) =>
        await runs.Latest(ticket.Identity.Id, cancellationToken) is not { } latest
        || (latest.State.Condition.AllowsNewRun && !await notices.IsOwedBy(latest.Id, cancellationToken));
}
