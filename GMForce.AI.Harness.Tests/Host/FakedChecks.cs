using FakeItEasy.Configuration;
using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.Tests.Host;

internal static class FakedChecks
{
    /// <summary>Every commit is built and deployed at once, and nobody else merges anything, until a test tells it otherwise.</summary>
    public static ICommitChecks Green()
    {
        var result = A.Fake<ICommitChecks>();
        _ = A.CallTo(() => result.ReportedFor(A<string>._, A<CancellationToken>._))
            .Returns([CommitChecks.Succeeded(CommitChecks.Build), CommitChecks.Succeeded(CommitChecks.Deployment)]);
        _ = A.CallTo(() => result.CommitsAfter(A<string>._, A<CancellationToken>._)).Returns([]);
        return result;
    }

    public static IReturnValueArgumentValidationConfiguration<Task<IReadOnlyList<CommitCheck>>> About(this ICommitChecks checks, string commit) =>
        A.CallTo(() => checks.ReportedFor(commit, A<CancellationToken>._));
}
