using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Tests.Host;

namespace GMForce.AI.Harness.Tests.Reviews;

/// <summary>How reviewers and the coding agent settle a change among themselves.</summary>
internal sealed class ReviewLoopFixture
{
    private static HandledTicket Reworked => HandledTicket.Published with { Implementations = 2, Pushes = 2, Reviews = 2 };

    /// <remarks>The numbers of comments are those of a change that was accepted at once, so nobody got a mail about the rework.</remarks>
    [Test]
    public async Task SettleReworkWithoutPerson()
    {
        await using var harness = await AfterOneRefusal();

        (await HandledTicket.Read(harness)).ShouldEqual(Reworked);
    }

    [Test]
    public async Task HandFindingsToSameSession()
    {
        await using var harness = await AfterOneRefusal();

        var work = harness.Agent.Implementations();

        (work[1].Session.Id, work[1].Prompt.Contains(ReviewReports.Mistake.What, StringComparison.Ordinal)).ShouldEqual((work[0].Session.Id, true));
    }

    [Test]
    public async Task ReviewOnlyWhatIsNew()
    {
        await using var harness = await AfterOneRefusal();

        Assert.That(harness.Agent.Reviews()[1].Prompt, Does.Contain($"git diff {ChangeSets.Head}..HEAD")
            .And.Contain(ReviewReports.Mistake.What).And.Contain("**Reply of the coding agent:** Done."));
    }

    [Test]
    public async Task ShowExchangeInDescription()
    {
        await using var harness = await AfterOneRefusal();

        Assert.That(harness.PullRequests.Description(), Does.StartWith(ChangeSets.Reference)
            .And.Contain("Review in round 1: changes wanted").And.Contain(ReviewReports.Mistake.What)
            .And.Contain("**Reply of the coding agent:** Done.").And.Contain("Review in round 2: accepted"));
    }

    /// <remarks>Only an ordinal comparison sees the characters without a width.</remarks>
    [Test]
    public async Task MakeAuthorsDescriptionSafe()
    {
        await using var harness = new RehearsedHarness();
        harness.Agent.AnswerOnce<ImplementationReport>(AgentOutcomes.Careless);

        await harness.Handle(Tickets.Flagged);

        Assert.That(harness.PullRequests.Description(),
            Does.StartWith($"{ChangeSets.Reference}\n\nUpdates @\u200Btypes/node. <\u200B!-- draft\n\n").Using(StringComparison.Ordinal));
    }

    [Test]
    public async Task RefuseRewrittenHistory()
    {
        await using var harness = new RehearsedHarness();
        harness.Agent.AnswerOnce<ReviewReport>(ReviewReports.Refusing);
        _ = A.CallTo(() => harness.Workspace.Collect(A<Worktree>._, A<CancellationToken>._))
            .Returns(ChangeSets.Valid).Once().Then.Returns(ChangeSets.Rewritten).Once().Then.Returns(ChangeSets.Valid);

        await harness.Handle(Tickets.Flagged);

        (await HandledTicket.Read(harness)).ShouldEqual(Reworked with { Implementations = 3 });
    }

    [Test]
    public async Task HandWorkToStrongerAgent()
    {
        await using var harness = new RehearsedHarness();
        harness.Agent.AnswerOnce<ReviewReport>(ReviewReports.Choosing(new AgentChoice("Coding", "opus", "It is harder than it looked.")));

        await harness.Handle(Tickets.Flagged);

        harness.Agent.Implementations().Select(request => $"{request.Profile.Name}, resumed: {request.Session.Exists}").ToArray()
            .ShouldEqual(["haiku, resumed: False", "opus, resumed: False"]);
    }

    /// <remarks>Each reviewer answers only once both were asked, so asking them one after another would end in the timeout.</remarks>
    [Test]
    public async Task AskReviewersAtSameTime()
    {
        await using var harness = new RehearsedHarness(ReviewSettings.TwoReviewers);
        harness.Agent.AnswerOnce<Estimate>(ReviewSettings.BothReviewers);
        var asked = 0;
        var everybody = new TaskCompletionSource();
        _ = harness.Agent.Asked<ReviewReport>().ReturnsLazily(async () =>
        {
            if (Interlocked.Increment(ref asked) == 2)
            {
                everybody.SetResult();
            }

            await everybody.Task.WaitAsync(TimeSpan.FromSeconds(30));
            return ReviewReports.Accepting;
        });

        await harness.Handle(Tickets.Flagged);

        (await HandledTicket.Read(harness)).ShouldEqual(HandledTicket.Published with { Reviews = 2 });
    }

    private static async Task<RehearsedHarness> AfterOneRefusal()
    {
        var result = new RehearsedHarness();
        result.Agent.AnswerOnce<ReviewReport>(ReviewReports.Refusing);
        await result.Handle(Tickets.Flagged);
        return result;
    }
}
