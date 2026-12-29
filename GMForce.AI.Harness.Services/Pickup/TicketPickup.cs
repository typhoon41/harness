using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Services.Decisions;
using GMForce.AI.Harness.Services.Pickup.Gates;
using GMForce.AI.Harness.Services.Runs;
using GMForce.AI.Harness.Services.Settings;
using GMForce.NDDD.Contracts;

namespace GMForce.AI.Harness.Services.Pickup;

/// <summary>Turns a flagged ticket into a run, when every gate allows it and the ticket suits the work in progress.</summary>
public class TicketPickup(
    ITicketRunRetrievalRepository runs,
    ITicketRunModificationRepository changes,
    IUsagePauseRetrievalRepository pauses,
    IUnitOfWork unitOfWork,
    PickupGates gates,
    TicketCandidates candidates,
    TicketChooser chooser,
    StageChain chain,
    DecisionLog decisions,
    HarnessSettings settings,
    TimeProvider clock)
{
    /// <summary>Takes one ticket at most, because the one after it is compared with what this one will touch.</summary>
    public async Task TakeNext(CancellationToken cancellationToken)
    {
        var load = await Observe(cancellationToken);
        if (!gates.AreOpen(load) || await candidates.Read(cancellationToken) is not { Count: > 0 } found)
        {
            return;
        }

        if (await chooser.Choose(found, load.Runs, cancellationToken) is { } picked)
        {
            Take(picked);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task<Workload> Observe(CancellationToken cancellationToken)
    {
        var pause = await pauses.Current(cancellationToken);
        return new Workload(await runs.Unfinished(cancellationToken), pause.IsActive(clock.GetUtcNow()) ? pause.ResumesAt : null);
    }

    private void Take(PickedTicket picked)
    {
        var ticket = picked.Ticket.Identity;
        var run = TicketRun.For(ticket, settings.Repository.BranchFor(ticket), chain.First, clock.GetUtcNow());
        run.Pay(picked.Cost);
        changes.Add(run);
        decisions.Add(run, picked.Decision);
    }
}
