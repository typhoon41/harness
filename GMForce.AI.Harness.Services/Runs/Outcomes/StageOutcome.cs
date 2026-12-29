using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Services.Decisions;

namespace GMForce.AI.Harness.Services.Runs.Outcomes;

/// <summary>What a stage decided. Each outcome moves the run itself, so the pipeline never asks which one it got.</summary>
/// <param name="Decision">Why, for the decision log. No outcome comes without it.</param>
public abstract record StageOutcome(Decision Decision)
{
    public abstract void Apply(TicketRun run, StageChain chain, DateTimeOffset now);
}
