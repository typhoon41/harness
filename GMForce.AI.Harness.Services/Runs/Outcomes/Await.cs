using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Services.Decisions;

namespace GMForce.AI.Harness.Services.Runs.Outcomes;

/// <summary>Something outside has to happen first. The stage looks again after a while.</summary>
/// <param name="What">What is missing, as the end of a sentence.</param>
public record Await(string What) : StageOutcome(new Decision(Decision.Harness, "wait", $"The run waits for {What}"))
{
    /// <summary>The same answer to every look would flood the decision log.</summary>
    public override bool IsNewsFor(TicketRun run) => run.State.Wait?.What != What;

    public override void Apply(TicketRun run, StageChain chain, DateTimeOffset now) => run.Await(What, now);
}
