using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Services.Decisions;
using GMForce.AI.Harness.Services.Pickup;
using GMForce.AI.Harness.Services.Pickup.Gates;
using GMForce.AI.Harness.Services.Settings;
using GMForce.AI.Harness.Tests.Host;
using GMForce.AI.Harness.Tests.Pickup.Sources;
using Microsoft.Extensions.Logging.Abstractions;

namespace GMForce.AI.Harness.Tests.Pickup;

/// <summary>When the harness may take another ticket.</summary>
internal sealed class GateFixture
{
    private static CancellationToken Cancellation => TestContext.CurrentContext.CancellationToken;

    [TestCaseSource(typeof(GateSource), nameof(GateSource.Cases))]
    public void OpenWithinLimits(GateData data)
    {
        var settings = new HarnessSettings { MaximumParallelRuns = 3 };
        var gates = new PickupGates([new PlaceGate(settings), new WaitingGate(settings), new EstimateGate(), new BudgetGate()],
            new PickupMemory(), new DecisionLog(NullLogger<DecisionLog>.Instance));

        var open = data.Looks.Select(look => gates.AreOpen(Load(look.InProgress, look.Waiting))).ToArray();

        open.ShouldEqual([.. data.Expected]);
    }

    [Test]
    public async Task WaitForEstimateOfTakenTicket()
    {
        await using var harness = new RehearsedHarness();
        harness.Put(Tickets.Numbered(8));
        await harness.Store(TicketRuns.Taken(7));

        await harness.TakeFlagged();

        Assert.That(await harness.Runs(), Has.Count.EqualTo(1));
    }

    [Test]
    public async Task PreferReleasedRunToNewTicket()
    {
        await using var harness = new RehearsedHarness(KeyValuePair.Create<string, string?>("Harness:MaximumParallelRuns", "1"));
        harness.Agent.AnswerOnce<ReviewReport>(ReviewReports.AskingForPerson);
        await harness.Handle(Tickets.Flagged);
        harness.PullRequests.Answer(new Remark(SettingsValues.Owner, "/approve"));
        harness.Put(Tickets.Numbered(8));

        await harness.TakeAnswers();
        await harness.TakeFlagged();

        Assert.That(await harness.Runs(), Has.Count.EqualTo(1));
    }

    [Test]
    public async Task TakeNothingBeforeReset()
    {
        await using var harness = new RehearsedHarness();
        harness.Put(Tickets.Flagged);
        await harness.SpendAllowance(TimeSpan.FromHours(3));

        await harness.TakeFlagged();
        var duringPause = await harness.Runs();
        harness.Clock.Advance(TimeSpan.FromHours(4));
        await harness.TakeFlagged();

        (duringPause.Count, (await harness.Runs()).Count).ShouldEqual((0, 1));
    }

    [Test]
    public async Task ExplainEveryReasonOnce()
    {
        await using var harness = new RehearsedHarness(KeyValuePair.Create<string, string?>("Harness:MaximumParallelRuns", "1"));
        await harness.Store(TicketRuns.Estimated(6), TicketRuns.Waiting(7), TicketRuns.Waiting(8));

        await harness.TakeFlagged();
        await harness.TakeFlagged();

        var lines = await harness.LogLines("decisions");
        Assert.That(lines.Single(), Does.Contain("stage=Pickup round= agent= | harness: take no other ticket for now")
            .And.Contain("No place is free, because at most 1 tickets are in progress at the same time.")
            .And.Contain("2 tickets wait for a person. New ones follow when fewer than 1 do."));
    }

    private static Workload Load(int inProgress, int waiting) =>
        new([.. Enumerable.Range(1, inProgress).Select(TicketRuns.Estimated), .. Enumerable.Range(11, waiting).Select(TicketRuns.Waiting)], null);
}
