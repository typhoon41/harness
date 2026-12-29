using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Services.Runs.Outcomes;

namespace GMForce.AI.Harness.Services.Runs.Stages;

/// <summary>Works only on the text that was estimated. Another text is another task, so the run starts over.</summary>
public abstract class EstimatedStage(ITicketSource tickets) : FlaggedStage(tickets)
{
    protected sealed override async Task<StageOutcome> Work(TicketRun run, Ticket ticket, CancellationToken cancellationToken) =>
        ticket.Fingerprint() == run.State.Fingerprint ? await WorkOnEstimated(run, ticket, cancellationToken) : new Restart();

    protected abstract Task<StageOutcome> WorkOnEstimated(TicketRun run, Ticket ticket, CancellationToken cancellationToken);
}
