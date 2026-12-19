using GMForce.AI.Harness.Services.Settings;

namespace GMForce.AI.Harness.Infrastructure.GitHub;

public class GitHubSettings
{
    public const string Section = $"{HarnessSettings.Section}:GitHub";

    public Uri? ApiUrl { get; init; }

    public string Token { get; init; } = "";
}
