using GMForce.AI.Harness.Agents;
using GMForce.AI.Harness.Domain.Exceptions;
using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Tests.Host;

namespace GMForce.AI.Harness.Tests.Runs;

/// <summary>What happens around a run: repeated polls, crashes, and people on the status page.</summary>
internal sealed class RunLifeFixture
{
    private static CancellationToken Cancellation => TestContext.CurrentContext.CancellationToken;

    [Test]
    public async Task TakeTicketOnlyOnce()
    {
        await using var harness = new RehearsedHarness();

        await harness.Handle(Tickets.Flagged);
        await harness.Handle(Tickets.Flagged);

        (await HandledTicket.Read(harness)).ShouldEqual(HandledTicket.Published);
    }

    [Test]
    public async Task TakeReflaggedTicketAgain()
    {
        await using var harness = new RehearsedHarness();
        harness.Agent.AnswerOnce<Estimate>(AgentOutcomes.NotReady);
        await harness.Handle(Tickets.Flagged);
        harness.Clock.Advance(TimeSpan.FromMinutes(1));

        await harness.Handle(Tickets.Edited);

        (await HandledTicket.Read(harness)).ShouldEqual(HandledTicket.Published with { Comments = 2 });
    }

    [Test]
    public async Task FinishInterruptedUnflagging()
    {
        await using var harness = new RehearsedHarness();
        await InterruptUnflagging(harness);

        await harness.DeliverNotices();

        (await HandledTicket.Read(harness)).ShouldEqual(HandledTicket.SentBack);
    }

    [Test]
    public async Task KeepOwedNoticeFromStartingWork()
    {
        await using var harness = new RehearsedHarness();
        await InterruptUnflagging(harness);

        await harness.TakeFlagged();

        Assert.That(await harness.Runs(), Has.Count.EqualTo(1));
    }

    [Test]
    public async Task RetryFailedRun()
    {
        await using var harness = new RehearsedHarness();
        harness.Agent.AnswerOnce<Estimate>(AgentOutcomes.Broken);
        await harness.Handle(Tickets.Flagged);
        var failed = (await harness.Runs()).Single();
        await harness.Control(control => control.Retry(failed.Id, Cancellation));
        harness.Clock.Advance(TimeSpan.FromMinutes(1));

        await harness.Handle(Tickets.Flagged);

        (await HandledTicket.Read(harness)).ShouldEqual(HandledTicket.Published with { Comments = 2 });
    }

    [Test]
    public async Task RetryOnlyTheFailedPublishing()
    {
        await using var harness = new RehearsedHarness();
        _ = A.CallTo(() => harness.Workspace.Push(A<string>._, A<string>._, A<CancellationToken>._))
            .ThrowsAsync(new HttpRequestException("The repository is unreachable.")).Once();
        await harness.Handle(Tickets.Flagged);
        var failed = (await harness.Runs()).Single();
        await harness.Control(control => control.Retry(failed.Id, Cancellation));

        await harness.Handle(Tickets.Flagged);

        (await HandledTicket.Read(harness)).ShouldEqual(HandledTicket.Published with { Comments = 2, Pushes = 2 });
    }

    [Test]
    public async Task ForgetOwedNoticeOnRetry()
    {
        await using var harness = new RehearsedHarness();
        harness.Agent.AnswerOnce<Estimate>(AgentOutcomes.Broken);
        harness.Put(Tickets.Flagged);
        await harness.TakeFlagged();
        await harness.WorkAll(Cancellation);
        var failed = (await harness.Runs()).Single();

        await harness.Control(control => control.Retry(failed.Id, Cancellation));
        await harness.DeliverNotices();

        harness.Tickets.Comments().ShouldEqual([]);
    }

    [Test]
    public async Task RefuseRetryOfCompletedRun()
    {
        await using var harness = new RehearsedHarness();
        await harness.Handle(Tickets.Flagged);
        var completed = (await harness.Runs()).Single();

        var retry = () => harness.Control(control => control.Retry(completed.Id, Cancellation));

        await retry.ShouldThrow<RunNotFailedException>();
    }

    [Test]
    public async Task CancelWaitingRun()
    {
        await using var harness = new RehearsedHarness();
        harness.Put(Tickets.Flagged);
        await harness.TakeFlagged();
        var waiting = (await harness.Runs()).Single();

        await harness.Control(control => control.Cancel(waiting.Id, Cancellation));
        await harness.DeliverNotices();

        (await HandledTicket.Read(harness)).ShouldEqual(HandledTicket.Cancelled with { Comments = 1 });
    }

    /// <remarks>The agent answers nobody at first, so every run that was started waits with exactly one request.</remarks>
    [Test]
    public async Task RunAtMostTheConfiguredNumber()
    {
        await using var harness = new RehearsedHarness(KeyValuePair.Create<string, string?>("Harness:MaximumParallelRuns", "2"));
        var answer = new TaskCompletionSource<AgentOutcome>();
        _ = harness.Agent.Asked<Estimate>().ReturnsLazily(() => answer.Task);
        Enumerable.Range(1, 5).Select(Tickets.Numbered).ToList().ForEach(harness.Put);
        await harness.Store(Enumerable.Range(1, 5).Select(TicketRuns.Taken));

        var waiting = await FillTwice(harness);
        answer.SetResult(AgentOutcomes.Ready);
        await harness.Scheduler.Drain();

        waiting.ShouldEqual(2);
    }

    /// <summary>Returns the runs that wait for the agent, after long enough for a third one to show up.</summary>
    private static async Task<int> FillTwice(RehearsedHarness harness)
    {
        await harness.Scheduler.Fill(Cancellation);
        await harness.Scheduler.Fill(Cancellation);
        await Task.Delay(1_000, Cancellation);
        return harness.Agent.Requests().Length;
    }

    /// <summary>The comment is posted, but the board fails before the flag is gone.</summary>
    private static async Task InterruptUnflagging(RehearsedHarness harness)
    {
        harness.Agent.AnswerOnce<Estimate>(AgentOutcomes.NotReady);
        harness.Tickets.BreakFlagRemovalOnce();
        var handle = () => harness.Handle(Tickets.Flagged);
        await handle.ShouldThrow<HttpRequestException>();
    }
}
