using System.ComponentModel;

namespace GMForce.AI.Harness.Domain.Models;

public record ImplementationReport(
    [property: Description("True when the ticket is fully implemented and committed. False when the work stopped.")] bool Completed,
    [property: Description("What was changed, or why the work stopped, in two or three sentences. After a review, what became of each finding.")]
    string Summary,
    [property: Description("Conventional Commits title of the pull request. Empty when not completed.")] string PullRequestTitle,
    [property: Description("What changed and why, for a reviewer who has not read the ticket. Empty when not completed.")] string PullRequestDescription,
    [property: Description("Every missing detail that stopped the work. Empty when completed.")] IReadOnlyList<MissingDetail> Missing,
    [property: Description("Why a person has to decide before the change goes on, or how to go on after the work stopped. Empty when nobody is needed.")]
    string HumanReason,
    [property: Description("Who should do a listed stage, now that the change is known. Leave out every stage whose agent is right already.")]
    IReadOnlyList<AgentChoice> Choices)
{
    public bool IsBlocked() => Missing.Count > 0;
}
