using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.Services.Runs.Reviews;

public class CoderAsked : IEscalationRule
{
    public IEnumerable<string> ReasonsFor(TicketRun run) =>
        run.State.Concern is { } concern ? [$"**{run.State.SessionAgent}**, who wrote the change: {concern}"] : [];
}
