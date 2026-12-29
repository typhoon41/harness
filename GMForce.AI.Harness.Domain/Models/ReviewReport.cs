using System.ComponentModel;

namespace GMForce.AI.Harness.Domain.Models;

public record ReviewReport(
    [property: Description("Your verdict on the change in two or three sentences.")] string Summary,
    [property: Description("Every finding. Empty when there is nothing to say.")] IReadOnlyList<Finding> Findings,
    [property: Description("Why a person has to decide before the change goes on. Empty when nobody is needed.")] string HumanReason,
    [property: Description("Who should do a listed stage, when the agent chosen so far is not the right one. Otherwise empty.")]
    IReadOnlyList<AgentChoice> Choices)
{
    public bool IsBlocking() => Findings.Any(finding => finding.Blocking);

    public bool NeedsHuman() => !string.IsNullOrWhiteSpace(HumanReason);

    public string Verdict() => NeedsHuman()
        ? "a person must decide"
        : $"{Findings.Count(finding => finding.Blocking)} of {Findings.Count} findings must be solved";

    /// <summary>Why the reviewer came to its verdict.</summary>
    public string Reason() => NeedsHuman() ? HumanReason : Summary;
}
