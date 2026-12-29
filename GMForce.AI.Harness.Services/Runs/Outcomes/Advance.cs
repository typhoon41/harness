using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.Services.Runs.Outcomes;

/// <summary>The stage is done. After the last one the run is complete.</summary>
public record Advance : StageOutcome
{
    public override void Apply(TicketRun run, StageChain chain, DateTimeOffset now)
    {
        if (chain.After(run.State.Stage) is { } next)
        {
            run.Enter(next);
            return;
        }

        run.Complete(now);
    }
}
