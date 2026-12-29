using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Infrastructure.Processes;
using Microsoft.Extensions.Logging;

namespace GMForce.AI.Harness.Infrastructure.Git;

public partial class GitWorkspace(
    MirrorRepository mirror,
    AgentRepository agent,
    WorktreeHistory history,
    AgentProcesses processes,
    WorkplaceSettings settings,
    ILogger<GitWorkspace> logger) : IWorkspace
{
    public async Task<Worktree> Prepare(Guid runId, string branch, CancellationToken cancellationToken)
    {
        var worktree = new Worktree(runId, agent.WorktreeFolder(runId), branch, agent.BaseBranch);
        if (!Directory.Exists(worktree.Folder))
        {
            await mirror.Refresh(cancellationToken);
            await agent.AddWorktree(runId, branch, cancellationToken);
        }
        return worktree;
    }

    public async Task<CommandResult> Execute(Worktree worktree, string command, CancellationToken cancellationToken)
    {
        var result = await Run(worktree, command, cancellationToken);
        if (!result.Succeeded)
        {
            LogFailedCommand(command, worktree.RunId, result.Tail());
        }
        return result;
    }

    public async Task<ChangeSet> Collect(Worktree worktree, CancellationToken cancellationToken)
    {
        var uncommitted = await history.Uncommitted(worktree, cancellationToken);
        var bundle = Path.Combine(settings.PrivateFolder, $"{worktree.RunId:N}.bundle");
        try
        {
            if (!await history.Bundle(worktree, bundle, cancellationToken))
            {
                return new ChangeSet("", [], [], uncommitted);
            }
            var (head, commits, paths) = await mirror.Import(worktree.RunId, bundle, cancellationToken);
            return new ChangeSet(head, commits, paths, uncommitted);
        }
        finally
        {
            File.Delete(bundle);
        }
    }

    public async Task<bool> BeginUpdate(Worktree worktree, CancellationToken cancellationToken)
    {
        await mirror.Refresh(cancellationToken);
        return await history.BeginMerge(worktree, cancellationToken);
    }

    public Task<bool> IsPublished(string branch, CancellationToken cancellationToken) => mirror.IsPublished(branch, cancellationToken);

    public Task Push(string branch, string commit, CancellationToken cancellationToken) => mirror.Push(branch, commit, cancellationToken);

    public async Task Remove(Guid runId, string branch, CancellationToken cancellationToken)
    {
        await agent.RemoveWorktree(runId, branch, cancellationToken);
        await mirror.Forget(runId, cancellationToken);
    }

    private async Task<CommandResult> Run(Worktree worktree, string command, CancellationToken cancellationToken)
    {
        string[] words = [.. settings.Shell.Split(' '), command];
        try
        {
            var outcome = await processes.Capture(new AgentCommand(worktree.RunId, worktree.Folder, words), cancellationToken);
            return new CommandResult(command, outcome.Succeeded, outcome.Output);
        }
        catch (TimeoutException exception)
        {
            return new CommandResult(command, false, exception.Message);
        }
    }

    [LoggerMessage(LogLevel.Warning, "'{Command}' of run {RunId} failed:\n{Output}")]
    private partial void LogFailedCommand(string command, Guid runId, string output);
}
