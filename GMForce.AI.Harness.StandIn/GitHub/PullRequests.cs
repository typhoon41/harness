using System.Collections.Concurrent;
using GMForce.AI.Harness.StandIn.Scenario;

namespace GMForce.AI.Harness.StandIn.GitHub;

internal sealed class PullRequests(RemoteRepository repository, BuildServer builds, TimeProvider clock)
{
    private readonly ConcurrentDictionary<int, PlayedPullRequest> _opened = new();
    private int _last;

    public IEnumerable<PlayedPullRequest> Opened => _opened.Values;

    public PlayedPullRequest Open(PlayedPullRequest pullRequest)
    {
        if (pullRequest.Title.Contains(Rehearsal.CollidingGreeting, StringComparison.Ordinal))
        {
            repository.Interfere($"{Rehearsal.CollidingGreeting}.cs");
        }

        var number = Interlocked.Increment(ref _last);
        return _opened[number] = pullRequest with { Number = number };
    }

    public PlayedPullRequest Find(int number) => _opened[number];

    public PlayedPullRequest Describe(int number, string title, string body) =>
        Change(number, pullRequest => pullRequest with { Title = title, Body = body });

    public PlayedPullRequest Comment(int number, string text)
    {
        var comment = new PlayedComment(clock.GetUtcNow(), text);
        return Change(number, pullRequest => pullRequest with { Comments = [.. pullRequest.Comments, comment] });
    }

    /// <summary>What people see below the pull request by now.</summary>
    public IReadOnlyList<PlayedComment> CommentsOn(int number) => Owner.Page(_opened[number].Comments, clock.GetUtcNow());

    /// <summary>Returns the commit on the base branch, or null when a rule of the repository forbids the merge.</summary>
    /// <param name="commit">What the harness believes to be the newest commit.</param>
    public string? Merge(int number, string commit)
    {
        var pullRequest = _opened[number];
        if (pullRequest.MergeCommit is not null || commit != repository.TipOf(pullRequest.Head) || !builds.HasBuilt(commit))
        {
            return null;
        }

        var result = repository.Merge(pullRequest.Head, pullRequest.Title);
        _ = Change(number, open => open with { MergeCommit = result });
        return result;
    }

    private PlayedPullRequest Change(int number, Func<PlayedPullRequest, PlayedPullRequest> change) =>
        _opened.AddOrUpdate(number, _ => throw new KeyNotFoundException(), (_, pullRequest) => change(pullRequest));
}
