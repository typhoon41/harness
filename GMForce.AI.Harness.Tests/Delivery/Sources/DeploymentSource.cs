using GMForce.AI.Harness.Tests.Host;
using GMForce.AI.Harness.Tests.Runs.Sources;

namespace GMForce.AI.Harness.Tests.Delivery.Sources;

/// <summary>What the build server can do with the commit in the base branch.</summary>
internal static class DeploymentSource
{
    private const string LaterCommit = "later";

    /// <summary>The question reaches the pull request, and the ticket has already heard about the merge.</summary>
    private static HandledTicket Asked => HandledTicket.Merged with { Status = "Waiting for you", Comments = 2, PullRequestComments = 1 };

    public static IEnumerable<TestCaseData> Cases
    {
        get
        {
            yield return Row("it takes a while", new GuardrailData(DeployLater, HandledTicket.Merged));
            yield return Row("it deploys only a later commit", new GuardrailData(DeployOnlyLaterCommit, HandledTicket.Merged));
            yield return Row("it fails", new GuardrailData(Fail, Asked));
            yield return Row("a later commit repairs it", new GuardrailData(RepairWithLaterCommit, HandledTicket.Merged));
            yield return Row("many newer commits hide the one it deployed", new GuardrailData(HideDeployedCommit, HandledTicket.Merged));
            yield return Row("many newer commits hide the one that repairs it", new GuardrailData(HideRepairingCommit, HandledTicket.Merged));
            yield return Row("it never says anything",
                new GuardrailData(harness => harness.Checks.About(PullRequestStatuses.MergeCommit).Returns([]), Asked));
        }
    }

    private static void DeployLater(RehearsedHarness harness) =>
        harness.Checks.About(PullRequestStatuses.MergeCommit).Returns([CommitChecks.Running(CommitChecks.Deployment)]).NumberOfTimes(3);

    private static void DeployOnlyLaterCommit(RehearsedHarness harness)
    {
        _ = harness.Checks.About(PullRequestStatuses.MergeCommit).Returns([]);
        AddLaterCommit(harness);
    }

    private static void Fail(RehearsedHarness harness) =>
        harness.Checks.About(PullRequestStatuses.MergeCommit).Returns([CommitChecks.Failed(CommitChecks.Deployment)]);

    private static void RepairWithLaterCommit(RehearsedHarness harness)
    {
        Fail(harness);
        AddLaterCommit(harness);
    }

    /// <summary>Ten commits came after the deployed one, and the build server says nothing about any of them.</summary>
    public static void HideDeployedCommit(RehearsedHarness harness)
    {
        string[] newer = [.. Enumerable.Range(1, 10).Select(number => $"newer {number}")];
        _ = harness.Checks.About(PullRequestStatuses.MergeCommit).Returns([]);
        _ = A.CallTo(() => harness.Checks.ReportedFor(A<string>.That.Matches(commit => newer.Contains(commit)), A<CancellationToken>._)).Returns([]);
        AddCommits(harness, [.. newer, LaterCommit]);
    }

    /// <summary>The deployment of the merge has failed, and the one of the hidden commit takes a while.</summary>
    private static void HideRepairingCommit(RehearsedHarness harness)
    {
        HideDeployedCommit(harness);
        Fail(harness);
        _ = harness.Checks.About(LaterCommit).Returns([CommitChecks.Running(CommitChecks.Deployment)]).Once();
    }

    private static void AddLaterCommit(RehearsedHarness harness) => AddCommits(harness, LaterCommit);

    private static void AddCommits(RehearsedHarness harness, params IReadOnlyList<string> commits) =>
        _ = A.CallTo(() => harness.Checks.CommitsAfter(PullRequestStatuses.MergeCommit, A<CancellationToken>._)).Returns(commits);

    private static TestCaseData Row(string name, GuardrailData data) => new TestCaseData(data).SetArgDisplayNames(name);
}
