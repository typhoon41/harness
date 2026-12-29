using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Services.Runs.Outcomes;

namespace GMForce.AI.Harness.Services.Runs.Stages;

/// <summary>One link of the chain a run passes. The pipeline applies the outcome and saves the run after each round.</summary>
public interface IStage
{
    /// <summary>What the stored runs call the stage, so it never changes.</summary>
    string Name { get; }

    Task<StageOutcome> Execute(TicketRun run, CancellationToken cancellationToken);
}
