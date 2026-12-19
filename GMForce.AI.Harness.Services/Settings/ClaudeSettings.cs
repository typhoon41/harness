using GMForce.AI.Harness.Domain.Claude;

namespace GMForce.AI.Harness.Services.Settings;

public class ClaudeSettings
{
    public string ExecutablePath { get; init; } = "claude";
    /// <summary>Another address for Claude's API, such as a gateway. Null uses Anthropic's.</summary>
    public Uri? ApiUrl { get; init; }

    public TimeSpan RunTimeout { get; init; }
    public int MaximumRepairRounds { get; init; }
    public IReadOnlyList<string> Marketplaces { get; init; } = [];
    public IReadOnlyList<string> RequiredPlugins { get; init; } = [];
    public IReadOnlyList<string> ReadinessTools { get; init; } = [];
    public IReadOnlyList<string> ImplementationTools { get; init; } = [];

    public ClaudeProfile Readiness(ModelsSettings models) =>
        new(models.Readiness.Model, models.Readiness.Effort, ReadinessTools);

    public ClaudeProfile Implementation(ModelsSettings models) =>
        new(models.Implementation.Model, models.Implementation.Effort, ImplementationTools);
}
