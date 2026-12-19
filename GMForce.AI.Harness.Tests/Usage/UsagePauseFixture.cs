using GMForce.AI.Harness.Domain.Claude;
using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Tests.Host;
using GMForce.AI.Harness.Tests.Usage.Sources;

namespace GMForce.AI.Harness.Tests.Usage;

public class UsagePauseFixture
{
    private static readonly TimeSpan Step = TimeSpan.FromMinutes(1);

    private static CancellationToken Cancellation => TestContext.CurrentContext.CancellationToken;

    [TestCaseSource(typeof(PauseSource), nameof(PauseSource.Cases))]
    public void LastUntilTheReset(PauseData data)
    {
        var interval = new RetryInterval(TimeSpan.FromMinutes(15), TimeSpan.FromHours(1));

        var pause = data.Before.Begin(data.ResetsAt(), PauseSource.Now, interval);

        pause.ShouldEqual(data.Expected());
    }

    [Test]
    public async Task ResumeSameSessionAfterReset()
    {
        await using var harness = new RehearsedHarness();
        harness.Claude.Reports.Enqueue(ClaudeOutcomes.Spent(harness.Clock.GetUtcNow().AddHours(3)));

        await Pass(harness, harness.Handle(Tickets.Flagged));

        var sessions = harness.Claude.Implementations.Select(request => request.Session).ToArray();
        sessions.ShouldEqual([new ClaudeSession(sessions[0].Id, false), new ClaudeSession(sessions[0].Id, true)]);
    }

    [Test]
    public async Task SpendNoRepairRoundOnPause()
    {
        await using var harness = new RehearsedHarness(KeyValuePair.Create<string, string?>("Harness:Claude:MaximumRepairRounds", "0"));
        harness.Claude.Reports.Enqueue(ClaudeOutcomes.Spent(null));
        harness.Claude.Reports.Enqueue(ClaudeOutcomes.Spent(null));

        await Pass(harness, harness.Handle(Tickets.Flagged));

        (await HandledTicket.Read(harness)).ShouldEqual(HandledTicket.Published with { Implementations = 3 });
    }

    [Test]
    public async Task HoldRunsAfterRestart()
    {
        await using var harness = new RehearsedHarness();
        await StopDuringPause(harness, TimeSpan.FromHours(3));
        await using var restarted = harness.Restarted();
        restarted.Tickets.Put(Tickets.Flagged);

        var work = restarted.WorkAll(Cancellation);
        restarted.Clock.Advance(TimeSpan.FromHours(2));
        _ = await Task.WhenAny(work, Task.Delay(300, Cancellation));
        var requestsDuringPause = restarted.Claude.Requests.Count;
        await Pass(restarted, work);

        (requestsDuringPause, restarted.Claude.Requests.Count).ShouldEqual((0, 2));
    }

    /// <summary>The allowance runs out during the readiness check and the harness is shut down before the reset.</summary>
    private static async Task StopDuringPause(RehearsedHarness harness, TimeSpan pause)
    {
        using var shutdown = new CancellationTokenSource();
        harness.Claude.Verdicts.Enqueue(ClaudeOutcomes.Spent(harness.Clock.GetUtcNow() + pause));
        harness.Tickets.Put(Tickets.Flagged);
        await harness.TakeFlagged();
        var work = harness.WorkAll(shutdown.Token);
        _ = await Task.WhenAny(work, Task.Delay(500, Cancellation));
        await shutdown.CancelAsync();
        await work.ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
    }

    /// <summary>Moves the played clock on until the work has passed every pause.</summary>
    private static async Task Pass(RehearsedHarness harness, Task work)
    {
        while (await Task.WhenAny(work, Task.Delay(5, Cancellation)) != work)
        {
            harness.Clock.Advance(Step);
        }
        await work;
    }
}
