using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.Services.Runs.Outcomes;

/// <summary>The ticket has another text than the one that was checked.</summary>
public record Restart : StageOutcome
{
    public override void Apply(TicketRun run, StageChain chain, DateTimeOffset now) => run.Enter(chain.First);
}
