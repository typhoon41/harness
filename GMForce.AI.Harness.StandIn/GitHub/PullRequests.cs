using System.Collections.Concurrent;
using GMForce.AI.Harness.StandIn.Scenario;

namespace GMForce.AI.Harness.StandIn.GitHub;

internal sealed class PullRequests(TimeProvider clock)
{
    private readonly ConcurrentDictionary<int, PlayedPullRequest> _opened = new();
    private int _last;

    public IEnumerable<PlayedPullRequest> Opened => _opened.Values;

    public PlayedPullRequest Open(PlayedPullRequest pullRequest)
    {
        var number = Interlocked.Increment(ref _last);
        return _opened[number] = pullRequest with { Number = number };
    }

    public PlayedPullRequest Describe(int number, string title, string body) =>
        Change(number, pullRequest => pullRequest with { Title = title, Body = body });

    public PlayedPullRequest Comment(int number, string text)
    {
        var comment = new PlayedComment(clock.GetUtcNow(), text);
        return Change(number, pullRequest => pullRequest with { Comments = [.. pullRequest.Comments, comment] });
    }

    /// <summary>What people see below the pull request by now.</summary>
    public IReadOnlyList<PlayedComment> CommentsOn(int number) => Owner.Page(_opened[number].Comments, clock.GetUtcNow());

    private PlayedPullRequest Change(int number, Func<PlayedPullRequest, PlayedPullRequest> change) =>
        _opened.AddOrUpdate(number, _ => throw new KeyNotFoundException(), (_, pullRequest) => change(pullRequest));
}
