using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.Services.Runs.Outcomes;

/// <summary>The stage needs another round, which confirms the flag and the ticket's text again.</summary>
public record Repeat : StageOutcome
{
    public override void Apply(TicketRun run, StageChain chain, DateTimeOffset now)
    {
        // The run already carries what the next round needs.
    }
}
