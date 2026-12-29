using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Services.Decisions;

namespace GMForce.AI.Harness.Services.Runs.Outcomes;

/// <summary>The change goes back to an earlier stage, without telling anybody.</summary>
/// <param name="Stage">The stage that does the work again.</param>
/// <param name="Feedback">Everything that has to change.</param>
public record Rework(string Stage, string Feedback, string Reason) : StageOutcome(
    new Decision(Decision.Harness, $"back to {Stage}", Reason))
{
    public override void Apply(TicketRun run, StageChain chain, DateTimeOffset now) => run.Rework(Stage, Feedback);
}
