using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Services.Settings;

namespace GMForce.AI.Harness.Infrastructure.Git;

/// <summary>The harness's own copy of the repository: the only one that fetches from and pushes to the remote.</summary>
public sealed class MirrorRepository(MirrorGit git, HarnessSettings settings) : IDisposable
{
    private const int NoMatchingBranch = 2;
    private readonly SemaphoreSlim _changing = new(1, 1);

    private string BaseReference => $"refs/heads/{settings.Repository.BaseBranch}";

    public async Task Refresh(CancellationToken cancellationToken)
    {
        await _changing.WaitAsync(cancellationToken);
        try
        {
            if (!File.Exists(Path.Combine(git.Folder, "HEAD")))
            {
                _ = await git.Run(["init", "--bare", "--initial-branch", settings.Repository.BaseBranch], cancellationToken);
            }
            _ = await git.Run(["fetch", "--no-tags", git.Remote.AbsoluteUri, $"+{BaseReference}:{BaseReference}"], cancellationToken);
        }
        finally
        {
            _ = _changing.Release();
        }
    }

    /// <summary>Reads a bundle's commits. The answers come from here, because the agent controls everything in its own copy.</summary>
    public async Task<(string Head, IReadOnlyList<Commit> Commits, IReadOnlyList<string> Paths)> Import(
        Guid runId, string bundle, CancellationToken cancellationToken)
    {
        var reference = Reference(runId);
        _ = await git.Run(["fetch", "--no-tags", bundle, $"+HEAD:{reference}"], cancellationToken);
        var head = await git.Run(["rev-parse", "--verify", $"{reference}^{{commit}}"], cancellationToken);
        var log = await git.Run(["log", "-z", "--format=%H%n%s%n%b", $"{BaseReference}..{reference}"], cancellationToken);
        var paths = await git.Run(["diff", "--name-only", "--no-renames", "-z", $"{BaseReference}...{reference}"], cancellationToken);
        return (head.Trim(), [.. Parts(log).Select(Parse)], Parts(paths));
    }

    public async Task<bool> IsPublished(string branch, CancellationToken cancellationToken)
    {
        var outcome = await git.Try(["ls-remote", "--exit-code", "--heads", git.Remote.AbsoluteUri, $"refs/heads/{branch}"], cancellationToken);
        return outcome.Succeeded || (outcome.ExitCode == NoMatchingBranch
            ? false
            : throw new InvalidOperationException($"The remote repository could not be read: {outcome.Output}"));
    }

    public async Task Push(string branch, string commit, CancellationToken cancellationToken) =>
        _ = await git.Run(["push", git.Remote.AbsoluteUri, $"{commit}:refs/heads/{branch}"], cancellationToken);

    public async Task Forget(Guid runId, CancellationToken cancellationToken)
    {
        if (File.Exists(Path.Combine(git.Folder, "HEAD")))
        {
            _ = await git.Run(["update-ref", "-d", Reference(runId)], cancellationToken);
        }
    }

    public void Dispose() => _changing.Dispose();

    private static string Reference(Guid runId) => $"refs/runs/{runId:N}";

    private static string[] Parts(string output) => output.Split('\0', StringSplitOptions.RemoveEmptyEntries);

    private static Commit Parse(string entry)
    {
        var lines = entry.Split('\n', 3);
        return new Commit(lines[0], lines[1], lines[2]);
    }
}
