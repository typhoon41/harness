using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Services.Settings;
using GMForce.NDDD.Contracts;

namespace GMForce.AI.Harness.Services.Scheduling;

public class TicketIntake(
    ITicketSource tickets,
    ITicketRunRetrievalRepository runs,
    ITicketRunModificationRepository changes,
    IUnitOfWork unitOfWork,
    HarnessSettings settings,
    TimeProvider clock)
{
    public async Task TakeFlagged(CancellationToken cancellationToken)
    {
        foreach (var ticket in await tickets.Flagged(cancellationToken))
        {
            if (ticket.IsFlagged && await IsNew(ticket, cancellationToken))
            {
                changes.Add(TicketRun.For(ticket.Identity, settings.Repository.BranchFor(ticket.Identity), clock.GetUtcNow()));
            }
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task<bool> IsNew(Ticket ticket, CancellationToken cancellationToken) =>
        await runs.Latest(ticket.Identity.Id, cancellationToken) is not { } latest || latest.AllowsNewRun();
}
