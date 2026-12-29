namespace GMForce.AI.Harness.Services.Settings;

public class ClaudeSettings
{
    public string ExecutablePath { get; init; } = "claude";

    /// <summary>Another address for Claude's API, such as a gateway. Null uses Anthropic's.</summary>
    public Uri? ApiUrl { get; init; }

    public TimeSpan RunTimeout { get; init; }
    public int MaximumRepairRounds { get; init; }
}
