using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Services.Decisions;

namespace GMForce.AI.Harness.Services.Runs.Outcomes;

/// <summary>Nobody wants the work any more.</summary>
public record Withdraw(string Reason) : StageOutcome(new Decision(Decision.Harness, "stop the run", Reason))
{
    public override void Apply(TicketRun run, StageChain chain, DateTimeOffset now) => run.Cancel(Reason, now);
}
