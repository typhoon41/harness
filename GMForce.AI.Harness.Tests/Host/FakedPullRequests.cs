using System.Collections.Concurrent;
using GMForce.AI.Harness.Domain.Contracts;

namespace GMForce.AI.Harness.Tests.Host;

public class PlayedPullRequests : IPullRequestPublisher
{
    private readonly ConcurrentQueue<string> _opened = new();

    public IReadOnlyList<string> Opened => [.. _opened];

    public Task<Uri> Open(string branch, string title, string body, CancellationToken cancellationToken)
    {
        _opened.Enqueue($"{branch}: {title}");
        return Task.FromResult(new Uri($"https://example.com/{branch}"));
    }
}
