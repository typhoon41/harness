using GMForce.AI.Harness.Tests.GitHub.Sources;
using GMForce.AI.Harness.Tests.Host;

namespace GMForce.AI.Harness.Tests.GitHub;

internal sealed class GitHubMergeFixture
{
    private static CancellationToken Cancellation => TestContext.CurrentContext.CancellationToken;

    /// <remarks>GitHub names a merge commit in every one of these cases, because it tries the merge beforehand.</remarks>
    [TestCaseSource(typeof(PullRequestStatusSource), nameof(PullRequestStatusSource.Cases))]
    public async Task ReadStatus(PullRequestStatusData data)
    {
        using var github = new FakedGitHub();
        github.PutOne("pulls/7", new
        {
            state = data.State,
            merged = data.Merged,
            merge_commit_sha = PullRequestStatuses.MergeCommit,
            mergeable_state = data.MergeableState,
            head = new { sha = ChangeSets.Head }
        });

        var status = await github.PullRequests().Look(FakedGitHub.PullRequest, Cancellation);

        status.ShouldEqual(data.Expected);
    }

    [Test]
    public async Task MergeOnlyNamedCommit()
    {
        using var github = new FakedGitHub();
        github.PutOne("PUT pulls/7/merge", new { sha = PullRequestStatuses.MergeCommit, merged = true });

        var commit = await github.PullRequests().Merge(FakedGitHub.PullRequest, ChangeSets.Head, "squash", Cancellation);

        (commit, github.Changes.Single()).ShouldEqual((PullRequestStatuses.MergeCommit,
            $$"""PUT pulls/7/merge {"sha":"{{ChangeSets.Head}}","merge_method":"squash"}"""));
    }
}
