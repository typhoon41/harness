using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.Services.Runs.Reviews;

/// <summary>Decides whether a person is mandatory. One reason is enough, however many reviewers are content.</summary>
public class Escalation(IEnumerable<IEscalationRule> rules)
{
    /// <summary>Returns every reason as a list, or null when the agents may go on alone.</summary>
    public string? ReasonFor(TicketRun run)
    {
        string[] reasons = [.. rules.SelectMany(rule => rule.ReasonsFor(run)).Select(reason => $"- {reason}")];
        return reasons.Length > 0 ? string.Join("\n", reasons) : null;
    }
}
