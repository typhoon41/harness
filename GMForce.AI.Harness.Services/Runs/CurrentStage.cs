using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Services.Runs.Outcomes;
using GMForce.AI.Harness.Services.Runs.Stages;

namespace GMForce.AI.Harness.Services.Runs;

/// <summary>Finds the stage a run is in and lets it work.</summary>
public class CurrentStage(IEnumerable<IStage> stages, StageChain chain)
{
    public async Task<StageOutcome> Execute(TicketRun run, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(run);
        var name = run.State.Stage;
        return chain.Includes(name) ? await stages.Single(stage => stage.Name == name).Execute(run, cancellationToken) : new Skip(name);
    }
}
