using System.ComponentModel;

namespace GMForce.AI.Harness.Domain.Models;

public record Estimate(
    [property: Description("True only when the ticket can be implemented without guessing anything.")] bool Ready,
    [property: Description("One or two sentences explaining the verdict.")] string Summary,
    [property: Description("Every missing detail. Empty when the ticket is ready.")] IReadOnlyList<MissingDetail> Missing,
    [property: Description("From 1, a renamed file or a changed text, to 10, a change across many areas with a high risk.")] int Complexity,
    [property: Description("What makes the ticket that easy or hard, in one sentence.")] string ComplexityReason,
    [property: Description("The files and folders the change will most likely touch, relative to the repository.")] IReadOnlyList<string> LikelyPaths,
    [property: Description("One entry for every listed stage. Empty when the ticket is not ready.")] IReadOnlyList<AgentChoice> Choices)
{
    /// <summary>A refusal that names nothing cannot be answered, and an approval with gaps is none.</summary>
    public bool IsSendingBack() => Missing.Count > 0;
}
