using GMForce.AI.Harness.Agents;
using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Services.Decisions;
using GMForce.AI.Harness.Services.Humans;
using GMForce.AI.Harness.Services.Runs.Outcomes;
using GMForce.AI.Harness.Services.Runs.Stages;

namespace GMForce.AI.Harness.Services.Runs.Delivery.Obstacles;

/// <summary>Lets the coding agent remove an obstacle. Each attempt ends in another review, so the review's limit counts here as well.</summary>
public class MergeRepair(HumanGate gate, AgentCatalogue catalogue)
{
    /// <param name="feedback">What the agent has to do.</param>
    public StageOutcome Order(TicketRun run, string reason, string feedback)
    {
        ArgumentNullException.ThrowIfNull(run);
        var rounds = run.State.Reviews.WithoutPerson();
        return rounds < catalogue.MaximumRoundsOf(ReviewStage.StageName)
            ? new Rework(CodingStage.StageName, feedback, reason)
            : gate.Ask(run, Decision.Harness, $"{reason} The agents could not solve it within {rounds} rounds.", run.State.Stage);
    }
}
