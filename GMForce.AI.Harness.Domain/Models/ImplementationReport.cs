using System.ComponentModel;

namespace GMForce.AI.Harness.Domain.Models;

public record ImplementationReport(
    [property: Description("True when the ticket is fully implemented and committed. False when a detail is missing.")] bool Completed,
    [property: Description("What was changed, or why the work stopped, in two or three sentences.")] string Summary,
    [property: Description("Conventional Commits title of the pull request. Empty when not completed.")] string PullRequestTitle,
    [property: Description("What changed and why, for a reviewer who has not read the ticket. Empty when not completed.")] string PullRequestDescription,
    [property: Description("Every missing detail that stopped the work. Empty when completed.")] IReadOnlyList<MissingDetail> Missing)
{
    public bool IsBlocked() => Missing.Count > 0;
}
