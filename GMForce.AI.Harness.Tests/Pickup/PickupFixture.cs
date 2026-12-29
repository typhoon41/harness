using GMForce.AI.Harness.Agents;
using GMForce.AI.Harness.Agents.Settings;
using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Services.Pickup;
using GMForce.AI.Harness.Tests.Host;
using GMForce.AI.Harness.Tests.Pickup.Sources;

namespace GMForce.AI.Harness.Tests.Pickup;

/// <summary>Which ticket the harness takes next.</summary>
internal sealed class PickupFixture
{
    private static CancellationToken Cancellation => TestContext.CurrentContext.CancellationToken;

    [Test]
    public async Task TakeMostUrgentWithoutAgent()
    {
        await using var harness = new RehearsedHarness();
        harness.Put(Tickets.Numbered(7) with { Priority = "3" });
        harness.Put(Tickets.Numbered(8) with { Priority = "1" });
        harness.Put(Tickets.Numbered(9) with { Priority = "2" });

        await harness.TakeFlagged();

        (await References(harness), harness.Agent.Requests().Length).ShouldEqual((["AB#8"], 0));
    }

    [Test]
    public async Task LeaveTicketsWithoutFlag()
    {
        await using var harness = new RehearsedHarness();
        harness.Put(Tickets.Unflagged);
        harness.Put(Tickets.Numbered(8) with { IsFlagged = false });

        await harness.TakeFlagged();

        Assert.That(await harness.Runs(), Is.Empty);
    }

    [TestCaseSource(typeof(PickupSource), nameof(PickupSource.Cases))]
    public async Task FollowAgentWithinList(PickupData data)
    {
        await using var harness = await WithWork();
        _ = harness.Agent.Asked<PickupReport>().Returns(data.Answer);

        await harness.TakeFlagged();

        (await References(harness)).ShouldEqual([.. data.Expected]);
    }

    [Test]
    public async Task AskAgainOnlyAfterChange()
    {
        await using var harness = await WithWork();
        _ = harness.Agent.Asked<PickupReport>().Returns(PickupReports.TakingNone);
        await harness.TakeFlagged();
        await harness.TakeFlagged();
        var unchanged = harness.Agent.Pickups().Length;
        harness.Put(Tickets.Numbered(8) with { Priority = "4" });

        await harness.TakeFlagged();

        (unchanged, harness.Agent.Pickups().Length).ShouldEqual((1, 2));
    }

    [TestCaseSource(typeof(RestartSource), nameof(RestartSource.Cases))]
    public async Task RememberAnswerAcrossRestart(RestartData data)
    {
        await using var harness = await WithWork();
        _ = harness.Agent.Asked<PickupReport>().Returns(data.Answer);
        await harness.TakeFlagged();
        await using var restarted = harness.Restarted();
        PutTickets(restarted);

        await restarted.TakeFlagged();

        restarted.Agent.Pickups().Length.ShouldEqual(data.ExpectedQuestions);
    }

    /// <remarks>The agent compares ten tickets at one go. One look asks it only once, so the last of them finds nothing new to ask.</remarks>
    [Test]
    public async Task CompareLessUrgentTicketsLater()
    {
        await using var harness = await WithWork();
        foreach (var id in Enumerable.Range(10, 10))
        {
            harness.Put(Tickets.Numbered(id) with { Priority = "3" });
        }

        _ = harness.Agent.Asked<PickupReport>().Returns(PickupReports.TakingNone);
        await harness.TakeFlagged();
        await harness.TakeFlagged();
        await harness.TakeFlagged();

        (await harness.LogLines("decisions")).Where(line => line.Contains("take no ticket now", StringComparison.Ordinal))
            .Select(line => line.Split(" | ")[2]).ToArray()
            .ShouldEqual(["instead of: AB#8, AB#9, AB#10, AB#11, AB#12, AB#13, AB#14, AB#15, AB#16, AB#17", "instead of: AB#18, AB#19"]);
    }

    [Test]
    public async Task AskAgainAfterReset()
    {
        await using var harness = await WithWork();
        harness.Agent.AnswerOnce<PickupReport>(AgentOutcomes.Spent(harness.Clock.GetUtcNow().AddHours(3)));
        await harness.TakeFlagged();
        await harness.TakeFlagged();
        var duringPause = harness.Agent.Pickups().Length;
        harness.Clock.Advance(TimeSpan.FromHours(4));

        await harness.TakeFlagged();

        (duringPause, await References(harness)).ShouldEqual((1, ["AB#7", "AB#8"]));
    }

    /// <remarks>While the harness waits for this agent, it reads no answers.</remarks>
    [Test]
    public async Task GiveUpOnSilentAgent()
    {
        await using var harness = await WithWork();
        _ = harness.Agent.Asked<PickupReport>().ReturnsLazily(async (AgentRequest _, CancellationToken cancellationToken) =>
        {
            harness.Clock.Advance(TimeSpan.FromMinutes(6));
            await Task.Delay(Timeout.Infinite, cancellationToken);
            return PickupReports.TakingNone;
        });

        await harness.TakeFlagged();

        Assert.That(await harness.LogLines("decisions"),
            Has.One.EndsWith("stage=Pickup round= agent= | haiku: take no ticket now | instead of: AB#8, AB#9 | because: It did not answer within 00:05:00."));
    }

    [Test]
    public async Task ShowAgentWhatIsInProgress()
    {
        await using var harness = await WithWork();

        await harness.TakeFlagged();

        var request = harness.Agent.Pickups().Single();
        Assert.That($"{request.Profile.Name}: {request.Prompt}", Does.StartWith("haiku: ")
            .And.Contain("[AB#7], will most likely touch: src/button.ts\n# Add a button")
            .And.Contain("[AB#8], priority: 1\n# Add a button").And.Contain("[AB#9], priority: 2\n# Add a button"));
    }

    [Test]
    public async Task ChargeChoiceToTakenTicket()
    {
        await using var harness = await WithWork();

        await harness.TakeFlagged();

        (await harness.Runs())[0].Cost.ShouldEqual(0.02m);
    }

    [Test]
    public async Task ExplainWhoWaitsForWhat()
    {
        await using var harness = await WithWork();
        _ = harness.Agent.Asked<PickupReport>().Returns(PickupReports.Taking("AB#9", new SkippedTicket("AB#8", "It changes the same button.")));

        await harness.TakeFlagged();

        (await harness.LogLines("decisions")).ShouldEqual(
        [
            "AB#8 run= stage=Pickup round= agent= | haiku: leave the ticket for later | instead of: none | because: It changes the same button.",
            "AB#9 stage=Estimation round=1 agent= | haiku: take the ticket | instead of: AB#8 | because: It touches nothing else."
        ]);
    }

    /// <remarks>Whoever wants to save the comparison leaves the stage out of the settings.</remarks>
    [Test]
    public async Task TakeMostUrgentWithoutConfiguredAgent()
    {
        var chooser = new TicketChooser(new AgentCatalogue(new ProcessSettings()), A.Dummy<ConflictCheck>());

        var picked = await chooser.Choose([Tickets.Numbered(8), Tickets.Numbered(9)], [TicketRuns.Estimated(7)], Cancellation);

        picked?.Ticket.Identity.Reference.ShouldEqual("AB#8");
    }

    /// <summary>AB#7 is being implemented, and AB#8 is more urgent than AB#9. AB#5 has no flag.</summary>
    private static async Task<RehearsedHarness> WithWork()
    {
        var result = new RehearsedHarness();
        PutTickets(result);
        await result.Store(TicketRuns.Estimated(7));
        return result;
    }

    private static void PutTickets(RehearsedHarness harness)
    {
        harness.Put(Tickets.Numbered(5) with { IsFlagged = false });
        harness.Put(Tickets.Numbered(7));
        harness.Put(Tickets.Numbered(8) with { Priority = "1" });
        harness.Put(Tickets.Numbered(9) with { Priority = "2" });
    }

    private static async Task<string[]> References(RehearsedHarness harness) =>
        [.. (await harness.Runs()).Select(run => run.State.Ticket.Reference).Order()];
}
