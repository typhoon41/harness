using GMForce.AI.Harness.Services.Settings;

namespace GMForce.AI.Harness.Codex;

public class CodexSettings
{
    public const string Section = $"{HarnessSettings.Section}:Codex";

    /// <summary>A key of OpenAI's API. Only the harness ever holds it.</summary>
    public string ApiKey { get; init; } = "";

    public string ExecutablePath { get; init; } = "codex";

    /// <summary>OpenAI's API, or another service that speaks its Responses API.</summary>
    public Uri ApiUrl { get; init; } = new("https://api.openai.com/v1");

    /// <summary>Where Codex reaches the harness, which passes its requests on.</summary>
    public Uri HarnessUrl { get; init; } = new("http://localhost:8080");

    public TimeSpan RunTimeout { get; init; }
}
