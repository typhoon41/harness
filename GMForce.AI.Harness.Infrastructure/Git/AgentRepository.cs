using GMForce.AI.Harness.Infrastructure.Processes;
using GMForce.AI.Harness.Services.Settings;

namespace GMForce.AI.Harness.Infrastructure.Git;

/// <summary>The agent's copy of the repository with one worktree per run.</summary>
public sealed class AgentRepository(AgentGit git, MirrorGit mirror, WorkplaceSettings workplace, HarnessSettings settings) : IDisposable
{
    private const string Origin = "mirror";
    private readonly SemaphoreSlim _changing = new(1, 1);
    private readonly string _folder = Path.Combine(workplace.AgentFolder, "repository");

    /// <summary>What git calls the base branch in every worktree.</summary>
    public string BaseBranch => $"{Origin}/{settings.Repository.BaseBranch}";

    /// <summary>The base branch as a name that no branch of an agent can take over.</summary>
    public string BaseReference => $"refs/remotes/{BaseBranch}";

    public string WorktreeFolder(Guid runId) => Path.Combine(workplace.AgentFolder, "worktrees", runId.ToString("N"));

    public async Task AddWorktree(Guid runId, string branch, CancellationToken cancellationToken)
    {
        await _changing.WaitAsync(cancellationToken);
        try
        {
            if (!Directory.Exists(_folder))
            {
                _ = await git.Run(runId, workplace.AgentFolder, ["clone", "--no-local", "--no-checkout", "--origin", Origin, mirror.Folder, _folder], cancellationToken);
            }

            await FetchBase(runId, cancellationToken);
            _ = await git.Run(runId, _folder, ["worktree", "add", "--no-track", "-b", branch, WorktreeFolder(runId), BaseReference], cancellationToken);
        }
        finally
        {
            _ = _changing.Release();
        }
    }

    public async Task RefreshBase(Guid runId, CancellationToken cancellationToken)
    {
        await _changing.WaitAsync(cancellationToken);
        try
        {
            await FetchBase(runId, cancellationToken);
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
                _ = await git.Run(runId, _folder, ["worktree", "remove", "--force", "--force", WorktreeFolder(runId)], cancellationToken);
            }

            _ = await git.Run(runId, _folder, ["worktree", "prune"], cancellationToken);
            _ = await git.Run(runId, _folder, ["update-ref", "-d", $"refs/heads/{branch}"], cancellationToken);
        }
        finally
        {
            _ = _changing.Release();
        }
    }

    public void Dispose() => _changing.Dispose();

    private Task FetchBase(Guid runId, CancellationToken cancellationToken) =>
        git.Run(runId, _folder, ["fetch", Origin, settings.Repository.BaseBranch], cancellationToken);
}
