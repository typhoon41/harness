using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Services.Runs.Outcomes;

namespace GMForce.AI.Harness.Services.Runs.Stages;

/// <summary>Asks the ticket source again before every round, so removing the flag stops the work.</summary>
public abstract class FlaggedStage(ITicketSource tickets) : IStage
{
    public abstract string Name { get; }

    public async Task<StageOutcome> Execute(TicketRun run, CancellationToken cancellationToken) =>
        await tickets.Find(run.State.Ticket.Id, cancellationToken) is { IsFlagged: true } ticket
            ? await Work(run, ticket, cancellationToken)
            : new Withdraw("The ticket is no longer flagged as ready.");

    /// <param name="ticket">The ticket as it is now.</param>
    protected abstract Task<StageOutcome> Work(TicketRun run, Ticket ticket, CancellationToken cancellationToken);
}
