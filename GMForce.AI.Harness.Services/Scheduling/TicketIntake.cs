using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Services.Decisions;
using GMForce.AI.Harness.Services.Runs;
using GMForce.AI.Harness.Services.Settings;
using GMForce.NDDD.Contracts;

namespace GMForce.AI.Harness.Services.Scheduling;

public class TicketIntake(
    ITicketSource tickets,
    ITicketRunRetrievalRepository runs,
    ITicketRunModificationRepository changes,
    INoticeRetrievalRepository notices,
    IUnitOfWork unitOfWork,
    StageChain chain,
    DecisionLog decisions,
    HarnessSettings settings,
    TimeProvider clock)
{
    public async Task TakeFlagged(CancellationToken cancellationToken)
    {
        foreach (var ticket in await tickets.Flagged(cancellationToken))
        {
            if (ticket.IsFlagged && await IsNew(ticket, cancellationToken))
            {
                Take(ticket);
            }
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private void Take(Ticket ticket)
    {
        var run = TicketRun.For(ticket.Identity, settings.Repository.BranchFor(ticket.Identity), chain.First, clock.GetUtcNow());
        changes.Add(run);
        decisions.Add(run, new Decision(Decision.Harness, "take the ticket", "It carries the flag, and no run is working on it."));
    }

    /// <summary>A ticket that came back flagged again gets a new run, but only once its old notice has removed the flag.</summary>
    private async Task<bool> IsNew(Ticket ticket, CancellationToken cancellationToken) =>
        await runs.Latest(ticket.Identity.Id, cancellationToken) is not { } latest
        || (latest.State.Condition.AllowsNewRun && !await notices.IsOwedBy(latest.Id, cancellationToken));
}
