using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Tests.Host;

namespace GMForce.AI.Harness.Tests.GitHub;

internal sealed class GitHubCommitChecksFixture
{
    private static CancellationToken Cancellation => TestContext.CurrentContext.CancellationToken;

    /// <remarks>Build servers use one of two ways to report, and the page of a pull request shows no difference.</remarks>
    [Test]
    public async Task ReadBothKindsOfChecks()
    {
        using var github = new FakedGitHub();
        github.PutOne($"commits/{ChangeSets.Head}/check-runs", new
        {
            check_runs = new[]
            {
                Run("build", "completed", "success"), Run("test", "completed", "failure"), Run("lint", "completed", "skipped"),
                Run("deploy", "in_progress", null)
            }
        });
        github.PutOne($"commits/{ChangeSets.Head}/status", new { statuses = new[] { Status("old build", "success"), Status("old test", "error"), Status("old deploy", "pending") } });

        var checks = await github.Checks().ReportedFor(ChangeSets.Head, Cancellation);

        checks.ToArray().ShouldEqual(
        [
            new CommitCheck("build", true, true, false, "Title Summary", "https://builds.example/build"),
            new CommitCheck("test", true, false, true, "Title Summary", "https://builds.example/test"),
            new CommitCheck("lint", true, false, false, "Title Summary", "https://builds.example/lint"),
            new CommitCheck("deploy", false, false, false, "Title Summary", "https://builds.example/deploy"),
            new CommitCheck("old build", true, true, false, "Text", ""),
            new CommitCheck("old test", true, false, true, "Text", ""),
            new CommitCheck("old deploy", false, false, false, "Text", "")
        ]);
    }

    /// <remarks>GitHub lists the oldest commit first.</remarks>
    [Test]
    public async Task ReadOnlyNewestCommits()
    {
        using var github = new FakedGitHub();
        github.PutOne($"compare/{PullRequestStatuses.MergeCommit}...main",
            new { commits = Enumerable.Range(1, 12).Select(number => new { sha = $"commit {number}" }).ToArray() });

        var commits = await github.Checks().CommitsAfter(PullRequestStatuses.MergeCommit, Cancellation);

        string.Join(", ", commits).ShouldEqual(
            "commit 12, commit 11, commit 10, commit 9, commit 8, commit 7, commit 6, commit 5, commit 4, commit 3");
    }

    private static object Run(string name, string status, string? conclusion) =>
        new { name, status, conclusion, html_url = $"https://builds.example/{name}", output = new { title = "Title", summary = "Summary" } };

    private static object Status(string context, string state) => new { context, state, description = "Text", target_url = (string?)null };
}
