namespace GMForce.AI.Harness.Infrastructure.Agents;

/// <summary>The stages that settings can name, by what each of them needs.</summary>
/// <param name="Unattended">Need an agent.</param>
/// <param name="Judged">Need an agent and somebody to ask.</param>
/// <param name="Optional">Need an agent as soon as the settings name them. The harness can also do without them.</param>
public record KnownStages(IReadOnlyList<string> Unattended, IReadOnlyList<string> Judged, IReadOnlyList<string> Optional)
{
    public IReadOnlyList<string> All => [.. Optional, .. Unattended, .. Judged];
}
