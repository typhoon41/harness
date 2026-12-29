using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Tests.Host;

namespace GMForce.AI.Harness.Tests.Logging;

/// <summary>What somebody finds in the log files after a ticket has been handled.</summary>
internal sealed class LogFilesFixture
{
    [Test]
    public async Task ExplainEveryDecision()
    {
        await using var harness = new RehearsedHarness();
        harness.Agent.AnswerOnce<ImplementationReport>(AgentOutcomes.Report("Button"));

        await harness.Handle(Tickets.Flagged);

        (await harness.LogLines("decisions")).ShouldEqual(
        [
            "AB#7 stage=Estimation round=1 agent= | harness: take the ticket | instead of: none | because: It carries the flag, and no run is working on it.",
            "AB#7 stage=Estimation round=1 agent= | sonnet: haiku does Coding | instead of: sonnet, opus, fable | because: One button needs no more.",
            "AB#7 stage=Estimation round=1 agent= | sonnet: the ticket is ready, complexity 2 of 10 | instead of: none | because: Clear. One button. Likely paths: src/button.ts",
            "AB#7 stage=Coding round=1 agent= | haiku: the change is finished | instead of: none | because: Done.",
            "AB#7 stage=Coding round=1 agent= | harness: the agent repairs the change | instead of: none | because: A check failed: - The pull request title 'Button' does not follow the commit convention.",
            "AB#7 stage=Coding round=2 agent= | haiku: the change is finished | instead of: none | because: Done.",
            "AB#7 stage=Coding round=2 agent= | harness: the change may be published | instead of: none | because: Every check passed for commit head.",
            "AB#7 stage=Publishing round=2 agent= | harness: the pull request https://example.com/agent/7-add-a-button is open | instead of: none | because: Commit head is pushed."
        ]);
    }

    [Test]
    public async Task LogEachStageOnItsOwn()
    {
        await using var harness = new RehearsedHarness();
        harness.Agent.AnswerOnce<ImplementationReport>(AgentOutcomes.Report("Button"));

        await harness.Handle(Tickets.Flagged);

        (await harness.LogLines("coding")).ShouldEqual(
        [
            "AB#7 stage=Coding round=1 agent= | Coding starts, round 1",
            "AB#7 stage=Coding round=1 agent=haiku | The change of haiku has problems:",
            "- The pull request title 'Button' does not follow the commit convention.",
            "AB#7 stage=Coding round=2 agent= | Coding starts, round 2"
        ]);
    }

    [Test]
    public async Task ExplainRefusedChoice()
    {
        await using var harness = new RehearsedHarness();
        harness.Agent.AnswerOnce<Estimate>(AgentOutcomes.Choosing(new AgentChoice("Coding", "gpt", "It is the best.")));

        await harness.Handle(Tickets.Flagged);

        Assert.That(await harness.LogLines("decisions"), Has.One.EndsWith(
            "harness: sonnet does Coding | instead of: haiku, opus, fable | because: sonnet wanted 'gpt', which the settings do not allow here."));
    }

    [Test]
    public async Task KeepDecisionsOnOneLine()
    {
        await using var harness = new RehearsedHarness();
        harness.Agent.AnswerOnce<Estimate>(AgentOutcomes.Choosing(new AgentChoice("Coding", "opus", "First.\n\nSecond.")));

        await harness.Handle(Tickets.Flagged);

        Assert.That(await harness.LogLines("decisions"), Has.One.EndsWith("because: First. Second."));
    }
}
