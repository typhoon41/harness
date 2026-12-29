using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.Services.Runs.Outcomes;

/// <summary>What a stage decided. Each outcome moves the run itself, so the pipeline never asks which one it got.</summary>
public abstract record StageOutcome
{
    public abstract void Apply(TicketRun run, StageChain chain, DateTimeOffset now);
}
