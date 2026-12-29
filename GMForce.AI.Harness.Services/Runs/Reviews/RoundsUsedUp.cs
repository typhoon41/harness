using GMForce.AI.Harness.Agents;
using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.Services.Runs.Reviews;

/// <summary>Agents that keep disagreeing would spend the allowance without an end.</summary>
public class RoundsUsedUp(AgentCatalogue catalogue) : IEscalationRule
{
    public IEnumerable<string> ReasonsFor(TicketRun run)
    {
        var rounds = run.State.Reviews.WithoutPerson();
        return run.State.Reviews.Latest() is { } latest && latest.IsBlocking() && rounds >= catalogue.MaximumRoundsOf(run.State.Stage)
            ? [$"The agents did not agree within {rounds} rounds."]
            : [];
    }
}
