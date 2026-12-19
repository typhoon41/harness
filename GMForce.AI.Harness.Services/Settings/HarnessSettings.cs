namespace GMForce.AI.Harness.Services.Settings;

public class HarnessSettings
{
    public const string Section = "Harness";

    public int MaximumParallelRuns { get; init; }
    public TimeSpan PollInterval { get; init; }
    public ModelsSettings Models { get; init; } = new();
    public ClaudeSettings Claude { get; init; } = new();
    public UsagePauseSettings UsagePause { get; init; } = new();
    public RepositorySettings Repository { get; init; } = new();
}
