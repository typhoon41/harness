using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Services.Decisions;

namespace GMForce.AI.Harness.Services.Runs.Outcomes;

/// <summary>The settings no longer have the run's stage, so nothing it stands for may happen. The last stage closes the run properly.</summary>
public record Skip(string Stage) : StageOutcome(new Decision(Decision.Harness, $"skip {Stage}", "The settings no longer switch it on."))
{
    public override void Apply(TicketRun run, StageChain chain, DateTimeOffset now) => run.Enter(chain.Last);
}
