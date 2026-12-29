using GMForce.AI.Harness.Agents;
using GMForce.AI.Harness.Codex.Gateway;
using GMForce.AI.Harness.Infrastructure.Processes;

namespace GMForce.AI.Harness.Codex;

public class CodexCommandLine(CodexSettings settings, WorkplaceSettings workplace)
{
    /// <param name="schemaFile">Holds the form of the answer.</param>
    /// <param name="threadId">Null starts a new session.</param>
    /// <remarks>
    /// Codex's own sandbox cannot start in a container without privileges, so the user it runs as sets the limits: an agent that only looks
    /// at the work of others gets one that cannot change a file.
    /// </remarks>
    public AgentCommand For(AgentRequest request, string schemaFile, string? threadId, GatewayPass pass) => new(request.Session.Id, request.Folder,
    [
        settings.ExecutablePath, "exec", .. Resume(threadId),
        "--json",
        "--output-schema", schemaFile,
        "--skip-git-repo-check",
        "--model", request.Profile.Model,
        .. Option("model_reasoning_effort", request.Profile.Effort),
        .. Option("openai_base_url", new Uri(settings.HarnessUrl, OpenAiGateway.Prefix).AbsoluteUri),
        .. Option("sandbox_mode", "danger-full-access"),
        .. Option("approval_policy", "never"),
        .. Option("web_search", "disabled"),
        "--disable", "multi_agent",
        "--disable", "remote_plugin",
        "-"
    ])
    {
        Account = request.Profile.ChangesFiles ? workplace.Agent() : workplace.Reader(),
        Input = request.Prompt,
        Timeout = settings.RunTimeout,
        Variables = new Dictionary<string, string> { ["CODEX_API_KEY"] = pass.Password }
    };

    /// <summary>For commands that manage Codex itself and need no login.</summary>
    public AgentCommand Maintenance(Account account, params IReadOnlyList<string> arguments) =>
        new(Guid.Empty, workplace.AgentFolder, [settings.ExecutablePath, .. arguments]) { Account = account };

    private static string[] Resume(string? threadId) => threadId is null ? [] : ["resume", threadId];

    private static string[] Option(string name, string value) => ["--config", $"{name}=\"{value}\""];
}
