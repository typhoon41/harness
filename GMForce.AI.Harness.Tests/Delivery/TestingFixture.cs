using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Tests.Delivery.Sources;
using GMForce.AI.Harness.Tests.Host;
using GMForce.AI.Harness.Tests.Runs.Sources;

namespace GMForce.AI.Harness.Tests.Delivery;

/// <summary>What becomes of a merged change after an agent has tried it on the test environment.</summary>
internal sealed class TestingFixture
{
    [TestCaseSource(typeof(TestResultSource), nameof(TestResultSource.Cases))]
    public async Task FollowTestResult(GuardrailData data)
    {
        await using var harness = new RehearsedHarness(DeliverySettings.Testing);
        data.Arrange(harness);

        await harness.Pass(harness.Handle(Tickets.Flagged));

        (await HandledTicket.Read(harness)).ShouldEqual(data.Expected);
    }

    [Test]
    public async Task TellTesterWhatToTry()
    {
        await using var harness = new RehearsedHarness(DeliverySettings.Testing);

        await harness.Handle(Tickets.Flagged);

        Assert.That(harness.Agent.Tests().Single().Prompt,
            Does.Contain(DeliverySettings.TestEnvironment).And.Contain("Adds a button.").And.Contain(Tickets.Flagged.Sections[0].Text));
    }

    /// <remarks>Nobody would ever merge more commits on a branch that is already merged.</remarks>
    [Test]
    public async Task RepairOnNewBranch()
    {
        await using var harness = await AfterOneFailure();

        harness.PullRequests.CallsTo(nameof(IPullRequests.Open)).Select(call => $"{call.Arguments[0]}").ToArray()
            .ShouldEqual(["agent/7-add-a-button", "agent/7-add-a-button-2"]);
    }

    [Test]
    public async Task HandFailuresToNewSession()
    {
        await using var harness = await AfterOneFailure();

        var repair = harness.Agent.Implementations()[1];
        (repair.Session.Exists, repair.Prompt.Contains(TestReports.Failure.Actual, StringComparison.Ordinal),
            repair.Prompt.Contains($"as commit {PullRequestStatuses.MergeCommit}", StringComparison.Ordinal)).ShouldEqual((false, true, true));
    }

    /// <remarks>
    /// The tester gets the current text and misses what it demands in addition. Only then is there something to change again, and the
    /// new text is estimated before that.
    /// </remarks>
    [Test]
    public async Task EstimateTicketEditedAfterMerge()
    {
        await using var harness = new RehearsedHarness(DeliverySettings.Testing);
        _ = harness.Agent.Asked<TestReport>().Invokes(() => harness.Put(Tickets.Edited)).Returns(TestReports.Failing).Once();

        await harness.Handle(Tickets.Flagged);

        var afterTest = harness.Agent.Requests().SkipWhile(request => request.Answer != typeof(TestReport)).Skip(1).Take(2).ToArray();
        (afterTest[0].Answer.Name, afterTest[1].Answer.Name, afterTest[1].Prompt.Contains(Tickets.Edited.Sections[0].Text, StringComparison.Ordinal),
            afterTest[1].Prompt.Contains(TestReports.Failure.Actual, StringComparison.Ordinal))
            .ShouldEqual((nameof(Estimate), nameof(ImplementationReport), true, true));
    }

    [Test]
    public async Task AcceptJudgementOfPerson()
    {
        await using var harness = new RehearsedHarness(DeliverySettings.Testing);
        harness.Agent.AnswerOnce<TestReport>(TestReports.AskingForPerson);
        await harness.Handle(Tickets.Flagged);
        harness.PullRequests.Answer(new Remark(SettingsValues.Owner, "/approve"));

        await harness.Continue();

        (await HandledTicket.Read(harness)).ShouldEqual(HandledTicket.Merged with { Tests = 1, Comments = 2, PullRequestComments = 1 });
    }

    private static async Task<RehearsedHarness> AfterOneFailure()
    {
        var result = new RehearsedHarness(DeliverySettings.Testing);
        result.Agent.AnswerOnce<TestReport>(TestReports.Failing);
        await result.Handle(Tickets.Flagged);
        return result;
    }
}
