using System.ComponentModel;

namespace GMForce.AI.Harness.Domain.Models;

public record AgentChoice(
    [property: Description("The stage, spelled as in the list.")] string Stage,
    [property: Description("The agent that should do it, spelled as in the list.")] string Agent,
    [property: Description("Why this agent is enough for the ticket and a cheaper one is not, in one sentence.")] string Reason)
{
    public bool IsFor(string stage) => Stage.Equals(stage, StringComparison.OrdinalIgnoreCase);
}
