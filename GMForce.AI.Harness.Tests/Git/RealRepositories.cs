using System.Diagnostics;
using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Infrastructure.Git;
using GMForce.AI.Harness.Infrastructure.Logging;
using GMForce.AI.Harness.Infrastructure.Processes;
using GMForce.AI.Harness.Services.Settings;
using GMForce.AI.Harness.Tests.Host;
using Microsoft.Extensions.Logging.Abstractions;

namespace GMForce.AI.Harness.Tests.Git;

/// <summary>A bare remote with one commit, and the real workspace on top of it. Commands run as the user of the tests.</summary>
internal sealed class RealRepositories : IDisposable
{
    private const string BaseBranch = "main";
    private readonly string _root = Directory.CreateTempSubdirectory("repositories-").FullName;
    private readonly MirrorRepository _mirror;
    private readonly AgentRepository _agent;

    public RealRepositories()
    {
        var remote = Folder("remote.git");
        _ = Git("init", "--bare", "--initial-branch", BaseBranch, remote);
        _ = Git("init", "--initial-branch", BaseBranch, Folder("first"));
        ChangeBase("README.md", "Start\n", "chore: start");

        var settings = new HarnessSettings
        {
            Repository = new() { Url = new Uri(remote), BaseBranch = BaseBranch, AuthorName = "Harness", AuthorEmail = "harness@localhost" }
        };
        var workplace = new WorkplaceSettings
        {
            PrivateFolder = Folder("private"),
            SharedFolder = Folder("shared"),
            AgentFolder = Folder("agent"),
            AgentHome = Folder("home"),
            AgentVariables = "PATH SYSTEMROOT TEMP TMP",
            Shell = GitShell.Command,
            CommandTimeout = TimeSpan.FromMinutes(1)
        };
        var processes = new AgentProcesses(new AgentStartInfo(workplace, settings), workplace,
            new CommandLog(new LogContent(""), CommandLog.Logger), TimeProvider.System);
        var mirror = new MirrorGit(workplace, settings, new GitCredential("", ""));
        var agent = new AgentGit(processes);
        _mirror = new MirrorRepository(mirror, settings);
        _agent = new AgentRepository(agent, mirror, workplace, settings);
        var history = new WorktreeHistory(agent, _agent);
        Workspace = new GitWorkspace(_mirror, _agent, history, processes, workplace, NullLogger<GitWorkspace>.Instance);
    }

    public GitWorkspace Workspace { get; }

    public FakedLog<CommandLog> CommandLog { get; } = new();

    public string[] RemoteLog(string branch) =>
        Git("--git-dir", Folder("remote.git"), "log", "--format=%s by %an", branch).Split('\n', StringSplitOptions.RemoveEmptyEntries);

    /// <summary>Somebody else's work reaches the base branch.</summary>
    public void ChangeBase(string file, string content, string subject)
    {
        var first = Folder("first");
        File.WriteAllText(Path.Combine(first, file), content);
        _ = Git("-C", first, "add", "--all");
        _ = Git("-C", first, "-c", "user.name=Somebody", "-c", "user.email=somebody@example.com", "commit", "--message", subject);
        _ = Git("-C", first, "push", Folder("remote.git"), BaseBranch);
    }

    public async Task<Worktree> WorktreeAfter(string branch, params string[] commands)
    {
        var cancellation = TestContext.CurrentContext.CancellationToken;
        var worktree = await Workspace.Prepare(Guid.NewGuid(), branch, cancellation);
        foreach (var command in commands)
        {
            var result = await Workspace.Execute(worktree, command, cancellation);
            if (!result.Succeeded)
            {
                throw new InvalidOperationException($"'{command}' failed: {result.Output}");
            }
        }
        return worktree;
    }

    public void Dispose()
    {
        _mirror.Dispose();
        _agent.Dispose();
        // Git marks its objects as read-only, which keeps Windows from deleting them.
        foreach (var file in new DirectoryInfo(_root).EnumerateFiles("*", SearchOption.AllDirectories))
        {
            file.Attributes = FileAttributes.Normal;
        }
        Directory.Delete(_root, true);
    }

    private string Folder(string name) => Directory.CreateDirectory(Path.Combine(_root, name)).FullName;

    private static string Git(params string[] arguments)
    {
        var result = Process.RunAndCaptureText("git", arguments);
        return result.ExitStatus.ExitCode == 0 ? result.StandardOutput : throw new InvalidOperationException(result.StandardError);
    }
}
