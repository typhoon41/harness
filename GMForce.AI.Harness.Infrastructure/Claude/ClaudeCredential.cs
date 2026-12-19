using GMForce.AI.Harness.Services.Settings;

namespace GMForce.AI.Harness.Infrastructure.Claude;

/// <summary>The token printed by <c>claude setup-token</c>.</summary>
public class ClaudeCredential
{
    public const string Section = $"{HarnessSettings.Section}:Claude";

    public string OAuthToken { get; init; } = "";
}
