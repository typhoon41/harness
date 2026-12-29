using GMForce.AI.Harness.Api.Models;
using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Tests.Host;
using GMForce.AI.Harness.Tests.Runs.Sources;

namespace GMForce.AI.Harness.Tests.Runs;

/// <summary>What people can read on the status page.</summary>
internal sealed class StatusPageFixture
{
    [TestCaseSource(typeof(ActivitySource), nameof(ActivitySource.Cases))]
    public async Task TellWhatRunWaitsFor(ActivityData data)
    {
        await using var harness = new RehearsedHarness();
        await harness.Store(data.Run);

        var overview = await harness.Observe();

        overview.Runs.Single().Activity.ShouldEqual(data.Expected);
    }

    [Test]
    public void NameAgentsAtWork()
    {
        var run = TicketRuns.Estimated(7);
        run.Choose([new AgentChoice("Coding", "sonnet", ""), new AgentChoice("Review", "opus", ""), new AgentChoice("Review", "haiku", "")]);
        run.Enter("Review");
        run.Begin(run.State.CreatedAt);

        var response = RunResponse.From(new ObservedRun(run, null));

        response.Status.ShouldEqual("Review by opus and haiku");
    }

    [Test]
    public async Task ExplainWhyNoTicketIsTaken()
    {
        await using var harness = new RehearsedHarness(KeyValuePair.Create<string, string?>("Harness:MaximumParallelRuns", "1"));
        await harness.Store(TicketRuns.Estimated(7));
        await harness.TakeFlagged();

        var overview = await harness.Observe();

        overview.WhyNoTicket.ShouldEqual("No place is free, because at most 1 tickets are in progress at the same time.");
    }

    [Test]
    public async Task StaySilentWhileTicketsCanBeTaken()
    {
        await using var harness = new RehearsedHarness();
        await harness.TakeFlagged();

        var overview = await harness.Observe();

        overview.WhyNoTicket.ShouldEqual(null);
    }
}
