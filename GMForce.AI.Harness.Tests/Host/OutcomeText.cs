using System.Globalization;
using GMForce.AI.Harness.Agents;
using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.Tests.Host;

/// <summary>Writes an outcome as text: its kind and what it carries. An answer has to be a <see cref="MissingDetail"/>.</summary>
internal static class OutcomeText
{
    public static string Describe(this AgentOutcome outcome)
    {
        if (outcome is AgentAnswer answer)
        {
            return string.Create(CultureInfo.InvariantCulture, $"Answer {((MissingDetail)answer.Content).What} {answer.SessionCost}");
        }

        return outcome is UsageSpent spent
            ? $"Spent {spent.ResetsAt?.ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture) ?? "unknown"}"
            : $"Failure {(outcome is AgentFailure failure ? failure.Reason : "")}";
    }
}
