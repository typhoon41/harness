using GMForce.AI.Harness.Tests.Host;

namespace GMForce.AI.Harness.Tests.GitHub.Sources;

internal static class PullRequestStatusSource
{
    public static IEnumerable<TestCaseData> Cases
    {
        get
        {
            yield return Row("open", new PullRequestStatusData("open", false, "clean", PullRequestStatuses.Open));
            yield return Row("not checked yet", new PullRequestStatusData("open", false, "unknown", PullRequestStatuses.Open));
            yield return Row("waits for checks", new PullRequestStatusData("open", false, "blocked", PullRequestStatuses.Open));
            yield return Row("conflict", new PullRequestStatusData("open", false, "dirty", PullRequestStatuses.Outdated));
            yield return Row("behind", new PullRequestStatusData("open", false, "behind", PullRequestStatuses.Outdated));
            yield return Row("closed", new PullRequestStatusData("closed", false, "unknown", PullRequestStatuses.Closed));
            yield return Row("merged", new PullRequestStatusData("closed", true, "unknown", PullRequestStatuses.Merged));
        }
    }

    private static TestCaseData Row(string name, PullRequestStatusData data) => new TestCaseData(data).SetArgDisplayNames(name);
}
