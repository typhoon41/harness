using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Tests.Host;
using GMForce.AI.Harness.Tests.Humans.Sources;

namespace GMForce.AI.Harness.Tests.Humans;

/// <summary>What a run that waits for a person makes of what people write.</summary>
internal sealed class AnswerFixture
{
    private static CancellationToken Cancellation => TestContext.CurrentContext.CancellationToken;

    [TestCaseSource(typeof(AnswerSource), nameof(AnswerSource.Cases))]
    public async Task FollowOnlyWantedPeople(AnswerData data)
    {
        await using var harness = await WithQuestion();
        harness.PullRequests.Answer(data.Remarks);

        await harness.Continue();

        (await HandledTicket.Read(harness)).ShouldEqual(data.Expected);
    }

    [Test]
    public async Task HandEveryWordToCoder()
    {
        await using var harness = await WithQuestion();
        harness.PullRequests.Answer(new Remark(SettingsValues.Owner, "`src/button.ts:3`: Why here?"),
            new Remark(SettingsValues.Owner, "/request-changes Use red."));

        await harness.Continue();

        Assert.That(harness.Agent.Implementations()[1].Prompt, Does.Contain("**owner wants changes.** `src/button.ts:3`: Why here?\n\nUse red."));
    }

    [Test]
    public async Task ShowDecisionInDescription()
    {
        await using var harness = await WithQuestion();
        var asked = harness.PullRequests.Description();
        harness.PullRequests.Answer(new Remark(SettingsValues.Owner, "/request-changes Use red."));

        await harness.Continue();

        Assert.That($"{asked}\n{harness.PullRequests.Description()}", Does.Contain("Review in round 1: a person must decide")
            .And.Contain("Review in round 1: owner wants changes").And.Contain("Review in round 2: accepted"));
    }

    [Test]
    public async Task TellThatAnswerWasNotUnderstood()
    {
        await using var harness = await WithQuestion();
        harness.PullRequests.Answer(new Remark(SettingsValues.Owner, "Fine."));
        await harness.Continue();
        Overview? overview = null;

        await harness.Control(async control => overview = await control.Observe(Cancellation));

        overview?.Runs.Single().Activity.ShouldEqual("Your answer was not understood. It has to start with /approve or /request-changes.");
    }

    [Test]
    public async Task GiveUpWaitingForUnflaggedTicket()
    {
        await using var harness = await WithQuestion();
        harness.Put(Tickets.Unflagged);

        await harness.Continue();

        (await HandledTicket.Read(harness)).ShouldEqual(HandledTicket.Asked with { Status = "Cancelled", IsFlagged = false });
    }

    [Test]
    public async Task WaitAcrossRestart()
    {
        await using var harness = await WithQuestion();
        await using var restarted = harness.Restarted();
        restarted.Put(Tickets.Flagged);
        _ = A.CallTo(() => restarted.PullRequests.RemarksAfter(A<Uri>._, A<string>._, A<CancellationToken>._))
            .Returns([new Remark(SettingsValues.Owner, "/approve")]);

        await restarted.Continue();

        (await HandledTicket.Read(restarted)).ShouldEqual(new HandledTicket("Completed", true, 1, 0, 0, 0) { PullRequestComments = 1 });
    }

    [Test]
    public async Task LeavePlaceToOtherTicket()
    {
        await using var harness = await WithQuestion(KeyValuePair.Create<string, string?>("Harness:MaximumParallelRuns", "1"));
        harness.Clock.Advance(TimeSpan.FromMinutes(1));
        harness.Put(Tickets.Numbered(8));
        await harness.TakeFlagged();
        await harness.Scheduler.Fill(Cancellation);

        await harness.Scheduler.Drain();

        (await harness.Runs()).Select(HandledTicket.StatusOf).ToArray().ShouldEqual(["Completed", "Waiting for you"]);
    }

    /// <remarks>The agents disagreed for as long as they may, and the person sent them back to work.</remarks>
    [Test]
    public async Task GiveAgentsNewRounds()
    {
        await using var harness = new RehearsedHarness(KeyValuePair.Create<string, string?>("Stages:Review:MaximumRounds", "2"));
        harness.Agent.Asked<ReviewReport>().ReturnsNextFromSequence(
            ReviewReports.Refusing, ReviewReports.Refusing, ReviewReports.Refusing, ReviewReports.Accepting);
        await harness.Handle(Tickets.Flagged);
        harness.PullRequests.Answer(new Remark(SettingsValues.Owner, "/request-changes Try again."));

        await harness.Continue();

        (await HandledTicket.Read(harness)).ShouldEqual(AnswerSource.Reworked with { Implementations = 4, Pushes = 4, Reviews = 4 });
    }

    private static async Task<RehearsedHarness> WithQuestion(params IEnumerable<KeyValuePair<string, string?>> settings)
    {
        var result = new RehearsedHarness(settings);
        result.Agent.AnswerOnce<ReviewReport>(ReviewReports.AskingForPerson);
        await result.Handle(Tickets.Flagged);
        return result;
    }
}
