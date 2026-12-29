using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Services.Decisions;

namespace GMForce.AI.Harness.Services.Runs.Outcomes;

/// <summary>The ticket has another text than the one that was checked.</summary>
public record Restart() : StageOutcome(new Decision(Decision.Harness, "start over", "The ticket's text has changed since it was estimated."))
{
    public override void Apply(TicketRun run, StageChain chain, DateTimeOffset now) => run.Restart(chain.First);
}
