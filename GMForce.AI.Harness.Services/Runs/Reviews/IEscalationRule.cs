using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.Services.Runs.Reviews;

/// <summary>A reason to ask a person about a reviewed change. A new rule is a new class and nothing else.</summary>
public interface IEscalationRule
{
    /// <summary>Empty when the rule needs nobody.</summary>
    IEnumerable<string> ReasonsFor(TicketRun run);
}
