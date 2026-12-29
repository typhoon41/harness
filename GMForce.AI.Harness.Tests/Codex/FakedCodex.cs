using GMForce.AI.Harness.Agents;
using GMForce.AI.Harness.Codex;
using GMForce.AI.Harness.Codex.Gateway;
using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Infrastructure.Agents;
using GMForce.AI.Harness.Infrastructure.Logging;
using GMForce.AI.Harness.Infrastructure.Processes;
using GMForce.AI.Harness.Services.Settings;
using GMForce.AI.Harness.Tests.Git;
using GMForce.AI.Harness.Tests.Host;
using Microsoft.Extensions.Logging.Abstractions;

namespace GMForce.AI.Harness.Tests.Codex;

/// <summary>
/// The real client with a script in place of Codex. The script knows one thread. It answers with the word that follows "exec" and
/// with the password it got.
/// </summary>
internal sealed class FakedCodex : IDisposable
{
    public const string KnownThread = "known-thread";

    private const string Script = $$$"""
        cat > /dev/null
        if [ "$2" = resume ] && [ "$3" != {{{KnownThread}}} ]; then
            echo "Error: no rollout found for thread id $3" >&2
            exit 1
        fi
        printf '%s\n' '{"type":"thread.started","thread_id":"{{{KnownThread}}}"}'
        printf '{"type":"item.completed","item":{"type":"agent_message","text":"{\\"what\\":\\"%s\\",\\"why\\":\\"\\",\\"suggestion\\":\\"%s\\"}"}}\n' "$2" "$CODEX_API_KEY"
        printf '%s\n' '{"type":"turn.completed","usage":{}}'
        """;

    private readonly DirectoryInfo _root = Directory.CreateTempSubdirectory("codex-");
    private readonly WorkplaceSettings _workplace;
    private readonly CodexClient _client;
    private readonly FakedLog<SessionLog> _log = new();

    public FakedCodex()
    {
        var program = Path.Combine(_root.FullName, "codex.sh");
        File.WriteAllText(program, Script.ReplaceLineEndings("\n"));
        _workplace = new WorkplaceSettings
        {
            PrivateFolder = Folder("private"),
            SharedFolder = Folder("shared"),
            AgentFolder = Folder("agent"),
            ReaderHome = Folder("home"),
            ReaderLauncher = GitShell.Command.Split(' ')[0],
            AgentVariables = "PATH SYSTEMROOT TEMP TMP"
        };
        var content = new LogContent("");
        var processes = new AgentProcesses(new AgentStartInfo(_workplace, new HarnessSettings()), _workplace,
            new CommandLog(content, NullLogger<CommandLog>.Instance), TimeProvider.System);
        var sessions = new AgentSessions(processes, A.Fake<IAgentActivity>(), new SessionLog(content, _log.Logger),
            NullLogger<AgentSessions>.Instance);
        var settings = new CodexSettings { ExecutablePath = program.Replace('\\', '/'), RunTimeout = TimeSpan.FromMinutes(1) };
        _client = new CodexClient(sessions, new CodexCommandLine(settings, _workplace), new CodexThreads(_workplace), new SchemaFiles(_workplace),
            new GatewayPasses(), content, NullLogger<CodexClient>.Instance);
    }

    /// <summary>What the log of the sessions shows.</summary>
    public string[] Log => _log.Messages;

    /// <summary>Returns how the script was started in the end.</summary>
    public async Task<string> Run(AgentSession session)
    {
        var profile = new AgentProfile("astra", CodexProvider.ProviderName, "a-model", "high", []);
        var request = new AgentRequest(Guid.NewGuid(), _workplace.AgentFolder, session, profile, "Do it.", typeof(MissingDetail));
        return (await _client.Run(request, TestContext.CurrentContext.CancellationToken)).Describe();
    }

    public void Remember(AgentSession session, string thread) => new CodexThreads(_workplace).For(session).Remember(thread);

    public void Dispose() => _root.Delete(true);

    private string Folder(string name) => _root.CreateSubdirectory(name).FullName;
}
