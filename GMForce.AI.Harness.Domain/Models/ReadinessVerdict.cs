using System.ComponentModel;

namespace GMForce.AI.Harness.Domain.Models;

public record ReadinessVerdict(
    [property: Description("True only when the ticket can be implemented without guessing anything.")] bool Ready,
    [property: Description("One or two sentences explaining the verdict.")] string Summary,
    [property: Description("Every missing detail. Empty when the ticket is ready.")] IReadOnlyList<MissingDetail> Missing)
{
    /// <summary>A refusal that names nothing cannot be answered, and an approval with gaps is none.</summary>
    public bool IsSendingBack() => Missing.Count > 0;
}
