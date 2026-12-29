namespace GMForce.AI.Harness.Infrastructure.Agents;

/// <summary>The stages that settings can name, by what each of them needs.</summary>
/// <param name="Unattended">Need an agent.</param>
/// <param name="Judged">Need an agent and somebody to ask.</param>
/// <param name="Attended">Need only somebody to ask or to tell.</param>
/// <param name="Optional">Those of all these that the harness can also do without.</param>
public record KnownStages(
    IReadOnlyList<string> Unattended,
    IReadOnlyList<string> Judged,
    IReadOnlyList<string> Attended,
    IReadOnlyList<string> Optional)
{
    public IReadOnlyList<string> All => [.. Unattended, .. Judged, .. Attended];

    public IReadOnlyList<string> Required => [.. All.Except(Optional)];
}
