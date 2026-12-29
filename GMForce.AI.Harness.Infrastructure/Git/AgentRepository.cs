using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Infrastructure.Processes;
using GMForce.AI.Harness.Services.Settings;

namespace GMForce.AI.Harness.Infrastructure.Git;

/// <summary>The agent's copy of the repository with one worktree per run. Git runs here only as the agent and never sees a token.</summary>
public sealed class AgentRepository(AgentProcesses processes, MirrorGit mirror, WorkplaceSettings workplace, HarnessSettings settings) : IDisposable
{
    private const string Origin = "mirror";
    private readonly SemaphoreSlim _changing = new(1, 1);
    private readonly string _folder = Path.Combine(workplace.AgentFolder, "repository");

    /// <summary>What git calls the base branch in every worktree.</summary>
    public string BaseBranch => $"{Origin}/{settings.Repository.BaseBranch}";

    private string Base => $"refs/remotes/{BaseBranch}";

    public string WorktreeFolder(Guid runId) => Path.Combine(workplace.AgentFolder, "worktrees", runId.ToString("N"));

    public async Task AddWorktree(Guid runId, string branch, CancellationToken cancellationToken)
    {
        await _changing.WaitAsync(cancellationToken);
        try
        {
            if (!Directory.Exists(_folder))
            {
                _ = await Run(runId, workplace.AgentFolder, ["clone", "--no-local", "--no-checkout", "--origin", Origin, mirror.Folder, _folder], cancellationToken);
            }
            _ = await Run(runId, _folder, ["fetch", Origin, settings.Repository.BaseBranch], cancellationToken);
            _ = await Run(runId, _folder, ["worktree", "add", "--no-track", "-b", branch, WorktreeFolder(runId), Base], cancellationToken);
        }
        finally
        {
            _ = _changing.Release();
        }
    }

    public async Task RemoveWorktree(Guid runId, string branch, CancellationToken cancellationToken)
    {
        if (!Directory.Exists(_folder))
        {
            return;
        }
        await _changing.WaitAsync(cancellationToken);
        try
        {
            if (Directory.Exists(WorktreeFolder(runId)))
            {
                _ = await Run(runId, _folder, ["worktree", "remove", "--force", "--force", WorktreeFolder(runId)], cancellationToken);
            }
            _ = await Run(runId, _folder, ["worktree", "prune"], cancellationToken);
            _ = await Run(runId, _folder, ["update-ref", "-d", $"refs/heads/{branch}"], cancellationToken);
        }
        finally
        {
            _ = _changing.Release();
        }
    }

    public async Task<IReadOnlyList<string>> Uncommitted(Worktree worktree, CancellationToken cancellationToken)
    {
        var status = await Run(worktree.RunId, worktree.Folder, ["status", "--porcelain", "--no-renames", "-z"], cancellationToken);
        return [.. status.Split('\0', StringSplitOptions.RemoveEmptyEntries).Select(entry => entry.Trim()).Where(entry => entry.Length > 0)];
    }

    /// <summary>Writes the worktree's commits to the file. Returns false when there are none.</summary>
    public async Task<bool> Bundle(Worktree worktree, string file, CancellationToken cancellationToken)
    {
        var count = await Run(worktree.RunId, worktree.Folder, ["rev-list", "--count", $"{Base}..HEAD"], cancellationToken);
        if (count.Trim() == "0")
        {
            return false;
        }
        await using var destination = File.Create(file);
        var command = Git(worktree.RunId, worktree.Folder, ["bundle", "create", "--quiet", "-", "HEAD", "--not", Base]);
        var exitCode = await processes.Copy(command, destination, cancellationToken);
        return exitCode == 0 ? true : throw new InvalidOperationException($"git bundle ended with {exitCode}.");
    }

    public void Dispose() => _changing.Dispose();

    private async Task<string> Run(Guid runId, string folder, IReadOnlyList<string> arguments, CancellationToken cancellationToken)
    {
        var outcome = await processes.Capture(Git(runId, folder, arguments), cancellationToken);
        return outcome.Succeeded
            ? outcome.Output
            : throw new InvalidOperationException($"git {arguments[0]} ended with {outcome.ExitCode}: {outcome.Output}");
    }

    private static AgentCommand Git(Guid runId, string folder, IReadOnlyList<string> arguments) => new(runId, folder, ["git", .. arguments]);
}
