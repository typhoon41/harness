using GMForce.AI.Harness.Agents;
using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Tests.Host;
using GMForce.AI.Harness.Tests.Usage.Sources;

namespace GMForce.AI.Harness.Tests.Usage;

internal sealed class UsagePauseFixture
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
        harness.Agent.AnswerOnce<ImplementationReport>(AgentOutcomes.Spent(harness.Clock.GetUtcNow().AddHours(3)));

        await Pass(harness, harness.Handle(Tickets.Flagged));

        var sessions = harness.Agent.Implementations().Select(request => request.Session).ToArray();
        sessions.ShouldEqual([new AgentSession(sessions[0].Id, false), new AgentSession(sessions[0].Id, true)]);
    }

    [Test]
    public async Task SpendNoRepairRoundOnPause()
    {
        await using var harness = new RehearsedHarness(KeyValuePair.Create<string, string?>("Harness:Claude:MaximumRepairRounds", "0"));
        _ = harness.Agent.Asked<ImplementationReport>().Returns(AgentOutcomes.Spent(null)).Twice();

        await Pass(harness, harness.Handle(Tickets.Flagged));

        (await HandledTicket.Read(harness)).ShouldEqual(HandledTicket.Published with { Implementations = 3 });
    }

    [Test]
    public async Task HoldRunsAfterRestart()
    {
        await using var harness = new RehearsedHarness();
        await StopDuringPause(harness, TimeSpan.FromHours(3));
        await using var restarted = harness.Restarted();
        restarted.Put(Tickets.Flagged);

        var work = restarted.WorkAll(Cancellation);
        restarted.Clock.Advance(TimeSpan.FromHours(2));
        _ = await Task.WhenAny(work, Task.Delay(300, Cancellation));
        var requestsDuringPause = restarted.Agent.Requests().Length;
        await Pass(restarted, work);

        (requestsDuringPause, restarted.Agent.Requests().Length).ShouldEqual((0, 3));
    }

    /// <remarks>Another run spends the allowance while this one is coding. Publishing needs no agent, but it waits like every stage.</remarks>
    [Test]
    public async Task HoldStageWithoutAgent()
    {
        await using var harness = new RehearsedHarness();
        _ = harness.Agent.Asked<ImplementationReport>().ReturnsLazily(async () =>
        {
            await harness.SpendAllowance(TimeSpan.FromHours(3));
            return AgentOutcomes.Finished;
        });

        var work = harness.Handle(Tickets.Flagged);
        _ = await Task.WhenAny(work, Task.Delay(1_000, Cancellation));
        var pushesDuringPause = harness.Workspace.CallsTo(nameof(IWorkspace.Push)).Length;
        await Pass(harness, work);

        (pushesDuringPause, harness.Workspace.CallsTo(nameof(IWorkspace.Push)).Length).ShouldEqual((0, 1));
    }

    /// <summary>The allowance runs out during the estimation and the harness is shut down before the reset.</summary>
    private static async Task StopDuringPause(RehearsedHarness harness, TimeSpan pause)
    {
        using var shutdown = new CancellationTokenSource();
        harness.Agent.AnswerOnce<Estimate>(AgentOutcomes.Spent(harness.Clock.GetUtcNow() + pause));
        harness.Put(Tickets.Flagged);
        await harness.TakeFlagged();
        var work = harness.WorkAll(shutdown.Token);
        _ = await Task.WhenAny(work, Task.Delay(500, Cancellation));
        await shutdown.CancelAsync();
        await work.ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
    }

    /// <summary>Moves the faked clock on until the work has passed every pause.</summary>
    private static async Task Pass(RehearsedHarness harness, Task work)
    {
        while (await Task.WhenAny(work, Task.Delay(5, Cancellation)) != work)
        {
            harness.Clock.Advance(Step);
        }
        await work;
    }
}
