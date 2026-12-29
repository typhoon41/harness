using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.Services.Runs.Outcomes;

/// <summary>Nobody wants the work any more.</summary>
public record Withdraw(string Reason) : StageOutcome
{
    public override void Apply(TicketRun run, StageChain chain, DateTimeOffset now) => run.Cancel(Reason, now);
}
