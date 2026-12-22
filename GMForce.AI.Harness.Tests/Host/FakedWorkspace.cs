using System.Collections.Concurrent;
using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.Tests.Host;

/// <summary>A workspace in which every round of work leaves the next queued change, or a valid one.</summary>
public class PlayedWorkspace : IWorkspace
{
    private readonly ConcurrentQueue<string> _pushed = new();

    public Queue<ChangeSet> Changes { get; } = new();

    public HashSet<string> PublishedBranches { get; } = [];

    /// <summary>Commands that fail, with the number of times they still do.</summary>
    public Dictionary<string, int> FailingCommands { get; } = [];

    public IReadOnlyList<string> Pushed => [.. _pushed];

    public Task<Worktree> Prepare(Guid runId, string branch, CancellationToken cancellationToken) =>
        Task.FromResult(new Worktree(runId, "worktree", branch));

    public Task<CommandResult> Execute(Worktree worktree, string command, CancellationToken cancellationToken)
    {
        var failures = FailingCommands.GetValueOrDefault(command);
        FailingCommands[command] = failures - 1;
        return Task.FromResult(new CommandResult(command, failures <= 0, $"Output of {command}"));
    }

    public Task<ChangeSet> Collect(Worktree worktree, CancellationToken cancellationToken) =>
        Task.FromResult(Changes.TryDequeue(out var change) ? change : ChangeSets.ValidFor(worktree));

    public Task<bool> IsPublished(string branch, CancellationToken cancellationToken) => Task.FromResult(PublishedBranches.Contains(branch));

    public Task Push(string branch, string commit, CancellationToken cancellationToken)
    {
        _pushed.Enqueue($"{commit} to {branch}");
        return Task.CompletedTask;
    }

    public Task Remove(Guid runId, string branch, CancellationToken cancellationToken) => Task.CompletedTask;
}
