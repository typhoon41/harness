using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Services.Decisions;

namespace GMForce.AI.Harness.Services.Runs.Outcomes;

/// <summary>The stage is done. After the last one the run is complete.</summary>
public record Advance(Decision Decision) : StageOutcome(Decision)
{
    public override void Apply(TicketRun run, StageChain chain, DateTimeOffset now)
    {
        if (chain.After(run.State.Stage) is [var next, ..])
        {
            run.Enter(next);
            return;
        }

        run.Complete(now);
    }
}
