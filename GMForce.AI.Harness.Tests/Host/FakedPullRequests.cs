using GMForce.AI.Harness.Domain.Contracts;

namespace GMForce.AI.Harness.Tests.Host;

internal static class FakedPullRequests
{
    public static IPullRequestPublisher Accepting()
    {
        var result = A.Fake<IPullRequestPublisher>();
        _ = A.CallTo(() => result.Open(A<string>._, A<string>._, A<string>._, A<CancellationToken>._))
            .ReturnsLazily((string branch, string _, string _, CancellationToken _) => new Uri($"https://example.com/{branch}"));
        return result;
    }
}
