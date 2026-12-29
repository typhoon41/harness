using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Tests.Host;
using GMForce.AI.Harness.Tests.Runs.Sources;

namespace GMForce.AI.Harness.Tests.Runs;

/// <summary>Which agent of the settings gets which work.</summary>
internal sealed class AgentChoiceFixture
{
    private static CancellationToken Cancellation => TestContext.CurrentContext.CancellationToken;

    [TestCaseSource(typeof(AgentChoiceSource), nameof(AgentChoiceSource.Cases))]
    public async Task WorkWithExpectedAgent(AgentChoiceData data)
    {
        await using var harness = new RehearsedHarness();
        harness.Agent.AnswerOnce<Estimate>(AgentOutcomes.Choosing(data.Proposed));

        await harness.Handle(Tickets.Flagged);

        Coders(harness).ShouldEqual([data.Expected]);
    }

    [Test]
    public async Task OfferEveryAgentOfTheStage()
    {
        await using var harness = new RehearsedHarness(
            KeyValuePair.Create<string, string?>("Agents:sonnet:GoodFor", "most work"),
            KeyValuePair.Create<string, string?>("Agents:haiku:GoodFor", "small work"));

        await harness.Handle(Tickets.Flagged);

        Assert.That(harness.Agent.Requests()[0].Prompt, Does.Contain("Coding:\n- sonnet: most work\n- haiku: small work\n- opus: "));
    }

    [Test]
    public async Task TellCoderWhoReviewsSoFar()
    {
        await using var harness = new RehearsedHarness();

        await harness.Handle(Tickets.Flagged);

        Assert.That(harness.Agent.Implementations().Single().Prompt, Does.Contain("Review, so far opus:\n- opus: ").And.Not.Contain("Coding:\n"));
    }

    /// <remarks>The author knows best what the change has become, so its choice wins over the one from before the work.</remarks>
    [Test]
    public async Task ReviewWithAgentTheCoderChose()
    {
        await using var harness = new RehearsedHarness();
        harness.Agent.AnswerOnce<ImplementationReport>(AgentOutcomes.FinishedChoosing(new AgentChoice("Review", "haiku", "One line.")));

        await harness.Handle(Tickets.Flagged);

        harness.Agent.Reviews().Select(request => request.Profile.Name).ToArray().ShouldEqual(["haiku"]);
    }

    [Test]
    public async Task AskOnlyAsManyReviewersAsAllowed()
    {
        await using var harness = new RehearsedHarness();
        harness.Agent.AnswerOnce<Estimate>(AgentOutcomes.Choosing(
            new AgentChoice("Review", "sonnet", "It is risky."), new AgentChoice("Review", "haiku", "A second look is cheap.")));

        await harness.Handle(Tickets.Flagged);

        harness.Agent.Reviews().Select(request => request.Profile.Name).ToArray().ShouldEqual(["sonnet"]);
    }

    [Test]
    public async Task KeepChosenAgentAfterRestart()
    {
        await using var harness = new RehearsedHarness();
        await StopDuringCoding(harness);
        await using var restarted = harness.Restarted();
        restarted.Put(Tickets.Flagged);

        await restarted.WorkAll(Cancellation);

        Coders(restarted).ShouldEqual(["haiku"]);
    }

    [Test]
    public async Task ReplaceAgentThatLeftSettings()
    {
        await using var harness = new RehearsedHarness();
        await StopDuringCoding(harness);
        await using var restarted = harness.Restarted(KeyValuePair.Create<string, string?>("Stages:Coding:Agents:1", "opus"));
        restarted.Put(Tickets.Flagged);

        await restarted.WorkAll(Cancellation);

        Coders(restarted).ShouldEqual(["sonnet"]);
    }

    [Test]
    public async Task ChooseAgainForEditedTicket()
    {
        await using var harness = new RehearsedHarness();
        harness.Agent.AnswerOnce<Estimate>(AgentOutcomes.Choosing(new AgentChoice("Coding", "opus", "Hard.")));
        await StopDuringCoding(harness);
        await using var restarted = harness.Restarted();
        restarted.Put(Tickets.Edited);

        await restarted.WorkAll(Cancellation);

        Coders(restarted).ShouldEqual(["haiku"]);
    }

    private static async Task StopDuringCoding(RehearsedHarness harness)
    {
        using var shutdown = new CancellationTokenSource();
        _ = harness.Agent.Asked<ImplementationReport>().ReturnsLazily(async () =>
        {
            await shutdown.CancelAsync();
            shutdown.Token.ThrowIfCancellationRequested();
            return AgentOutcomes.Finished;
        });
        harness.Put(Tickets.Flagged);
        await harness.TakeFlagged();
        await harness.WorkAll(shutdown.Token).ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
    }

    private static string[] Coders(RehearsedHarness harness) =>
        [.. harness.Agent.Implementations().Select(request => request.Profile.Name)];
}
