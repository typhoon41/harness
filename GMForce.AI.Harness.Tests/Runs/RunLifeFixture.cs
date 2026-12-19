using GMForce.AI.Harness.Domain.Exceptions;
using GMForce.AI.Harness.Tests.Host;

namespace GMForce.AI.Harness.Tests.Runs;

/// <summary>What happens around a run: repeated polls, crashes, and people on the status page.</summary>
public class RunLifeFixture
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
        harness.Claude.Verdicts.Enqueue(ClaudeOutcomes.NotReady);
        await harness.Handle(Tickets.Flagged);
        harness.Clock.Advance(TimeSpan.FromMinutes(1));

        await harness.Handle(Tickets.Edited);

        (await HandledTicket.Read(harness)).ShouldEqual(HandledTicket.Published with { Comments = 2 });
    }

    [Test]
    public async Task FinishInterruptedUnflagging()
    {
        await using var harness = new RehearsedHarness();
        harness.Claude.Verdicts.Enqueue(ClaudeOutcomes.NotReady);
        harness.Tickets.IsBrokenForFlags = true;
        _ = Assert.ThrowsAsync<HttpRequestException>(() => harness.Handle(Tickets.Flagged));
        harness.Tickets.IsBrokenForFlags = false;

        await harness.DeliverNotices();

        (await HandledTicket.Read(harness)).ShouldEqual(HandledTicket.SentBack);
    }

    [Test]
    public async Task KeepOwedNoticeFromStartingWork()
    {
        await using var harness = new RehearsedHarness();
        harness.Claude.Verdicts.Enqueue(ClaudeOutcomes.NotReady);
        harness.Tickets.IsBrokenForFlags = true;
        _ = Assert.ThrowsAsync<HttpRequestException>(() => harness.Handle(Tickets.Flagged));

        await harness.TakeFlagged();

        Assert.That(await harness.Runs(), Has.Count.EqualTo(1));
    }

    [Test]
    public async Task RetryFailedRun()
    {
        await using var harness = new RehearsedHarness();
        harness.Claude.Verdicts.Enqueue(ClaudeOutcomes.Broken);
        await harness.Handle(Tickets.Flagged);
        var failed = (await harness.Runs()).Single();
        await harness.Control(control => control.Retry(failed.Id, Cancellation));
        harness.Clock.Advance(TimeSpan.FromMinutes(1));

        await harness.Handle(Tickets.Flagged);

        (await HandledTicket.Read(harness)).ShouldEqual(HandledTicket.Published with { Comments = 2 });
    }

    [Test]
    public async Task RefuseRetryOfCompletedRun()
    {
        await using var harness = new RehearsedHarness();
        await harness.Handle(Tickets.Flagged);
        var completed = (await harness.Runs()).Single();

        var retry = () => harness.Control(control => control.Retry(completed.Id, Cancellation));

        await Assert.ThatAsync(retry, Throws.TypeOf<RunNotFailedException>());
    }

    [Test]
    public async Task CancelWaitingRun()
    {
        await using var harness = new RehearsedHarness();
        harness.Tickets.Put(Tickets.Flagged);
        await harness.TakeFlagged();
        var waiting = (await harness.Runs()).Single();

        await harness.Control(control => control.Cancel(waiting.Id, Cancellation));
        await harness.DeliverNotices();

        (await HandledTicket.Read(harness)).ShouldEqual(HandledTicket.Cancelled with { Comments = 1 });
    }

    [Test]
    public async Task RunAtMostTheConfiguredNumber()
    {
        await using var harness = new RehearsedHarness(KeyValuePair.Create<string, string?>("Harness:MaximumParallelRuns", "2"));
        var hold = new TaskCompletionSource();
        harness.Claude.Hold = hold.Task;
        foreach (var id in Enumerable.Range(1, 5))
        {
            harness.Tickets.Put(Tickets.Numbered(id));
        }
        await harness.TakeFlagged();

        await harness.Scheduler.Fill(Cancellation);
        await harness.Scheduler.Fill(Cancellation);
        // Long enough for a third run to show up, if one had been started.
        await Task.Delay(1_000, Cancellation);
        hold.SetResult();
        await harness.Scheduler.Drain();

        harness.Claude.MostAtOnce.ShouldEqual(2);
    }
}
