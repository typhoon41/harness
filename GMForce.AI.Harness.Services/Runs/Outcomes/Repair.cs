using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Services.Decisions;

namespace GMForce.AI.Harness.Services.Runs.Outcomes;

/// <summary>The stage needs another round, which confirms the flag and the ticket's text again.</summary>
/// <param name="Problems">What the round left wrong, one problem per line.</param>
public record Repair(string Problems) : StageOutcome(
    new Decision(Decision.Harness, "the agent repairs the change", $"A check failed: {Problems.Split('\n')[0]}"))
{
    public override void Apply(TicketRun run, StageChain chain, DateTimeOffset now) => run.Repair(Problems);
}
