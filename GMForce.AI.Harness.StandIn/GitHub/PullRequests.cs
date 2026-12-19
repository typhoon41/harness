using System.Collections.Concurrent;

namespace GMForce.AI.Harness.StandIn.GitHub;

internal sealed class PullRequests
{
    private readonly ConcurrentQueue<PlayedPullRequest> _opened = new();

    public IReadOnlyCollection<PlayedPullRequest> Opened => _opened;

    public PlayedPullRequest Open(PlayedPullRequest pullRequest)
    {
        _opened.Enqueue(pullRequest);
        return pullRequest;
    }
}
