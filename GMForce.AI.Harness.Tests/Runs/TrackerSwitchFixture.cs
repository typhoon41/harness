using GMForce.AI.Harness.Domain.Enumerations;
using GMForce.AI.Harness.Domain.Exceptions;
using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Tests.Host;

namespace GMForce.AI.Harness.Tests.Runs;

/// <summary>What happens to the runs of one tracker after the settings name another one.</summary>
internal sealed class TrackerSwitchFixture
{
    private static CancellationToken Cancellation => TestContext.CurrentContext.CancellationToken;

    [Test]
    public async Task WorkOnlyOnTheNewTracker()
    {
        await using var before = await WithWaitingRun();
        await using var after = before.RestartedOn(Tracker.Jira);
        after.Clock.Advance(TimeSpan.FromMinutes(1));

        await after.Handle(Tickets.SameIdInJira);

        (await Statuses(after)).ShouldEqual(["Jira: Completed", "AzureBoards: Queued"]);
    }

    [Test]
    public async Task KeepOwedNoticeForItsTracker()
    {
        await using var before = new RehearsedHarness();
        before.Claude.AnswerOnce<ReadinessVerdict>(ClaudeOutcomes.NotReady);
        before.Put(Tickets.Flagged);
        await before.TakeFlagged();
        await before.WorkAll(Cancellation);
        await using var after = before.RestartedOn(Tracker.Jira);

        await after.DeliverNotices();
        await before.DeliverNotices();

        (after.Tickets.Comments().Length, before.Tickets.Comments().Length).ShouldEqual((0, 1));
    }

    [Test]
    public async Task ContinueAfterSwitchingBack()
    {
        await using var before = await WithWaitingRun();
        await using var between = before.RestartedOn(Tracker.Jira);
        await between.WorkAll(Cancellation);
        await using var after = between.RestartedOn(Tracker.AzureBoards);

        await after.Handle(Tickets.Flagged);

        (await Statuses(after)).ShouldEqual(["AzureBoards: Completed"]);
    }

    [Test]
    public async Task RefuseToStopWaitingRun()
    {
        await using var before = await WithWaitingRun();
        await using var after = before.RestartedOn(Tracker.Jira);
        var waiting = (await after.Runs()).Single();

        var cancel = () => after.Control(control => control.Cancel(waiting.Id, Cancellation));

        await cancel.ShouldThrow<RunOfOtherTrackerException>();
    }

    [Test]
    public async Task ExplainWhyRunWaits()
    {
        await using var before = await WithWaitingRun();
        await using var after = before.RestartedOn(Tracker.Jira);
        Overview? overview = null;

        await after.Control(async control => overview = await control.Observe(Cancellation));

        overview?.Runs.Single().Activity.ShouldEqual("Waits until AzureBoards is the ticket source again.");
    }

    private static async Task<RehearsedHarness> WithWaitingRun()
    {
        var result = new RehearsedHarness();
        result.Put(Tickets.Flagged);
        await result.TakeFlagged();
        return result;
    }

    private static async Task<string[]> Statuses(RehearsedHarness harness) =>
        [.. (await harness.Runs()).Select(run => $"{run.State.Ticket.Tracker.DisplayName}: {run.State.Status.DisplayName}")];
}
