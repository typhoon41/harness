using GMForce.AI.Harness.Domain.Claude;
using GMForce.AI.Harness.Infrastructure.Processes;
using GMForce.AI.Harness.Services.Settings;

namespace GMForce.AI.Harness.Infrastructure.Claude;

public class ClaudeCommandLine(HarnessSettings settings, ClaudeCredential credential)
{
    private const string NoAttribution = """{"attribution":{"commit":"","pr":""}}""";

    /// <param name="resumes">False creates the session under its id, also when an earlier start never got that far.</param>
    public AgentCommand For(ClaudeRequest request, AnswerSchema schema, bool resumes) => new(request.Worktree.RunId, request.Worktree.Folder,
    [
        settings.Claude.ExecutablePath,
        "--print",
        "--output-format", "stream-json",
        "--verbose",
        "--model", request.Profile.Model,
        "--effort", request.Profile.Effort,
        "--permission-mode", "dontAsk",
        "--strict-mcp-config",
        "--settings", NoAttribution,
        "--json-schema", schema.Text(),
        resumes ? "--resume" : "--session-id", request.Session.Id.ToString(),
        "--allowedTools", string.Join(",", request.Profile.Tools)
    ])
    {
        Input = request.Prompt,
        Timeout = settings.Claude.RunTimeout,
        Variables = Variables()
    };

    /// <summary>For commands that manage Claude Code itself and need no login.</summary>
    public AgentCommand Maintenance(string folder, params IReadOnlyList<string> arguments) =>
        new(Guid.Empty, folder, [settings.Claude.ExecutablePath, .. arguments]);

    private Dictionary<string, string> Variables()
    {
        var result = new Dictionary<string, string>
        {
            ["CLAUDE_CODE_OAUTH_TOKEN"] = credential.OAuthToken,
            ["CLAUDE_CODE_DISABLE_NONESSENTIAL_TRAFFIC"] = "1",
            ["DISABLE_UPDATES"] = "1"
        };
        if (settings.Claude.ApiUrl is { } apiUrl)
        {
            result["ANTHROPIC_BASE_URL"] = apiUrl.AbsoluteUri.TrimEnd('/');
        }
        return result;
    }
}
