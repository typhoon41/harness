using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Tests.Host;
using GMForce.AI.Harness.Tests.Runs.Sources;

namespace GMForce.AI.Harness.Tests.Delivery.Sources;

/// <summary>What can happen to an accepted change before the harness has merged it.</summary>
internal static class MergeSource
{
    private static HandledTicket Repaired => HandledTicket.Merged with { Implementations = 2, Pushes = 2, Reviews = 2 };

    public static IEnumerable<TestCaseData> Cases
    {
        get
        {
            yield return Row("nothing is in the way", new GuardrailData(_ => { }, HandledTicket.Merged));
            yield return Row("the build has to finish first", new GuardrailData(FinishBuildLater, HandledTicket.Merged));
            yield return Row("the build failed", new GuardrailData(FailBuildOnce, Repaired));
            yield return Row("the build fails for ever",
                new GuardrailData(FailBuild, HandledTicket.Asked with { Implementations = 3, Pushes = 3, Reviews = 3 }));
            yield return Row("the build never finishes",
                new GuardrailData(harness => ReportBuild(harness, CommitChecks.Running(CommitChecks.Build)), HandledTicket.Asked));
            yield return Row("the build is never reported",
                new GuardrailData(harness => ReportBuild(harness, CommitChecks.Succeeded("Something else")), HandledTicket.Asked));
            yield return Row("the base branch has changed", new GuardrailData(OutdateOnce, Repaired));
            yield return Row("somebody else has pushed", new GuardrailData(harness => Show(harness, PullRequestStatuses.PushedByStranger), HandledTicket.Asked));
            yield return Row("a person was faster",
                new GuardrailData(harness => Show(harness, PullRequestStatuses.Merged), HandledTicket.Merged with { Merges = 0 }));
            yield return Row("a person has closed it",
                new GuardrailData(harness => Show(harness, PullRequestStatuses.Closed), HandledTicket.Cancelled with { Implementations = 1, Pushes = 1, PullRequests = 1, Reviews = 1, IsFlagged = true }));
            yield return Row("the ticket has lost its flag",
                new GuardrailData(Unflag, HandledTicket.Cancelled with { Implementations = 1, Pushes = 1, PullRequests = 1, Reviews = 1 }));
            yield return Row("the page is out of order for a while", new GuardrailData(RefuseMergeOnce, HandledTicket.Merged with { Merges = 2 }));
        }
    }

    private static void FinishBuildLater(RehearsedHarness harness) =>
        harness.Checks.About(ChangeSets.Head).Returns([CommitChecks.Running(CommitChecks.Build)]).NumberOfTimes(3);

    private static void FailBuildOnce(RehearsedHarness harness) =>
        harness.Checks.About(ChangeSets.Head).Returns([CommitChecks.Failed(CommitChecks.Build)]).Once();

    private static void FailBuild(RehearsedHarness harness) => ReportBuild(harness, CommitChecks.Failed(CommitChecks.Build));

    private static void ReportBuild(RehearsedHarness harness, CommitCheck check) => harness.Checks.About(ChangeSets.Head).Returns([check]);

    private static void OutdateOnce(RehearsedHarness harness)
    {
        _ = harness.PullRequests.Looked().Returns(PullRequestStatuses.Outdated).Once();
        _ = harness.Workspace.UpdateBegun().Returns(true);
    }

    private static void Show(RehearsedHarness harness, PullRequestStatus status) => harness.PullRequests.Looked().Returns(status);

    private static void Unflag(RehearsedHarness harness) =>
        harness.Agent.Asked<ReviewReport>().Invokes(() => harness.Put(Tickets.Unflagged)).Returns(ReviewReports.Accepting);

    private static void RefuseMergeOnce(RehearsedHarness harness) =>
        harness.PullRequests.Merged().ThrowsAsync(new HttpRequestException("405: Base branch was modified.")).Once();

    private static TestCaseData Row(string name, GuardrailData data) => new TestCaseData(data).SetArgDisplayNames(name);
}
