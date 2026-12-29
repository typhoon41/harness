using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.Infrastructure.Git;

/// <summary>What is new in a worktree compared to the base branch, and the other way round.</summary>
public class WorktreeHistory(AgentGit git, AgentRepository repository)
{
    private const string Nothing = "0";

    public async Task<IReadOnlyList<string>> Uncommitted(Worktree worktree, CancellationToken cancellationToken)
    {
        var status = await Run(worktree, ["status", "--porcelain", "--no-renames", "-z"], cancellationToken);
        return [.. status.Split('\0', StringSplitOptions.RemoveEmptyEntries).Select(entry => entry.Trim()).Where(entry => entry.Length > 0)];
    }

    /// <summary>Writes the worktree's commits to the file. Returns false when there are none.</summary>
    public async Task<bool> Bundle(Worktree worktree, string file, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(worktree);
        if (await IsWithoutCommits(worktree, $"{repository.BaseReference}..HEAD", cancellationToken))
        {
            return false;
        }

        await using var destination = File.Create(file);
        string[] bundle = ["bundle", "create", "--quiet", "-", "HEAD", "--not", repository.BaseReference];
        await git.Copy(worktree.RunId, worktree.Folder, bundle, destination, cancellationToken);
        return true;
    }

    /// <summary>
    /// Merges the base branch into the worktree without committing it. A conflict is no failure: it stays in the files for the
    /// agent. Returns false when there is nothing to merge.
    /// </summary>
    public async Task<bool> BeginMerge(Worktree worktree, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(worktree);
        await repository.RefreshBase(worktree.RunId, cancellationToken);
        if (await IsWithoutCommits(worktree, $"HEAD..{repository.BaseReference}", cancellationToken))
        {
            return false;
        }

        if (await IsMerging(worktree, cancellationToken))
        {
            return true;
        }

        string[] merge = ["merge", "--no-commit", "--no-ff", repository.BaseReference];
        var outcome = await git.Try(worktree.RunId, worktree.Folder, merge, cancellationToken);
        return await IsMerging(worktree, cancellationToken)
            ? true
            : throw new InvalidOperationException($"git merge ended with {outcome.ExitCode}: {outcome.Output}");
    }

    private async Task<bool> IsWithoutCommits(Worktree worktree, string range, CancellationToken cancellationToken) =>
        (await Run(worktree, ["rev-list", "--count", range], cancellationToken)).Trim() == Nothing;

    private async Task<bool> IsMerging(Worktree worktree, CancellationToken cancellationToken) =>
        (await git.Try(worktree.RunId, worktree.Folder, ["rev-parse", "--verify", "--quiet", "MERGE_HEAD"], cancellationToken)).Succeeded;

    private Task<string> Run(Worktree worktree, IReadOnlyList<string> arguments, CancellationToken cancellationToken) =>
        git.Run(worktree.RunId, worktree.Folder, arguments, cancellationToken);
}
