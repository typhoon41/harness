using FakeItEasy.Configuration;
using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.Tests.Host;

internal static class FakedPullRequests
{
    public static IPullRequests Accepting()
    {
        var result = A.Fake<IPullRequests>();
        _ = A.CallTo(() => result.Open(A<string>._, A<string>._, A<string>._, A<CancellationToken>._))
            .ReturnsLazily((string branch, string _, string _, CancellationToken _) => new Uri($"https://example.com/{branch}"));
        _ = result.Looked().Returns(PullRequestStatuses.Open);
        _ = result.Merged().Returns(PullRequestStatuses.MergeCommit);
        result.Answer();
        return result;
    }

    /// <summary>Somebody answers the question on the pull request.</summary>
    public static void Answer(this IPullRequests pullRequests, params IReadOnlyList<Remark> remarks) =>
        _ = A.CallTo(() => pullRequests.RemarksAfter(A<Uri>._, A<string>._, A<CancellationToken>._))
            .ReturnsLazily((Uri _, string key, CancellationToken _) => pullRequests.HasComment(key) ? remarks : []);

    /// <summary>The harness looks at the page.</summary>
    public static IReturnValueArgumentValidationConfiguration<Task<PullRequestStatus>> Looked(this IPullRequests pullRequests) =>
        A.CallTo(() => pullRequests.Look(A<Uri>._, A<CancellationToken>._));

    /// <summary>The harness merges what it has reviewed. The page refuses any other commit.</summary>
    public static IReturnValueArgumentValidationConfiguration<Task<string>> Merged(this IPullRequests pullRequests) =>
        A.CallTo(() => pullRequests.Merge(A<Uri>._, ChangeSets.Head, "squash", A<CancellationToken>._));

    /// <summary>The description as people see it, which is the latest one.</summary>
    public static string Description(this IPullRequests pullRequests) =>
        $"{pullRequests.CallsTo(nameof(IPullRequests.Describe))[^1].Arguments[2]}";
}
