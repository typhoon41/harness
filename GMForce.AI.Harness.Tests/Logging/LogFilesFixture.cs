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
            "AB#7 stage=Estimation round=1 agent= | harness: take the ticket | instead of: none | because: It is the most urgent one, and nothing is in progress that it could conflict with.",
            "AB#7 stage=Estimation round=1 agent= | sonnet: haiku does Coding | instead of: sonnet, opus, fable | because: One button needs no more.",
            "AB#7 stage=Estimation round=1 agent= | harness: opus does Review | instead of: sonnet, haiku | because: sonnet named nobody, so the first agent of the stage does it.",
            "AB#7 stage=Estimation round=1 agent= | sonnet: the ticket is ready, complexity 2 of 10 | instead of: none | because: Clear. One button. Likely paths: src/button.ts",
            "AB#7 stage=Coding round=1 agent= | haiku: the change is finished | instead of: none | because: Done.",
            "AB#7 stage=Coding round=1 agent= | harness: the agent repairs the change | instead of: none | because: A check failed: - The pull request title 'Button' does not follow the commit convention.",
            "AB#7 stage=Coding round=2 agent= | haiku: the change is finished | instead of: none | because: Done.",
            "AB#7 stage=Coding round=2 agent= | harness: the change may be published | instead of: none | because: Every check passed for commit 1234567890.",
            "AB#7 stage=Publishing round=2 agent= | harness: the pull request https://example.com/agent/7-add-a-button is up to date | instead of: none | because: Commit 1234567890 is pushed.",
            "AB#7 stage=Review round=2 agent= | opus: 0 of 1 findings must be solved | instead of: none | because: It is fine.",
            "AB#7 stage=Review round=2 agent= | harness: the change is accepted | instead of: none | because: No reviewer found anything that must change.",
            "AB#7 stage=Handover round=2 agent= | harness: hand the pull request over | instead of: none | because: Only a person merges it."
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
    public async Task LogEveryFinding()
    {
        await using var harness = new RehearsedHarness();
        harness.Agent.AnswerOnce<ReviewReport>(ReviewReports.Refusing);

        await harness.Handle(Tickets.Flagged);

        (await harness.LogLines("review")).ShouldEqual(
        [
            "AB#7 stage=Review round=1 agent= | Review starts, round 1",
            "AB#7 stage=Review round=1 agent=opus | opus found (blocking: true) at 'src/button.ts:3': The button does nothing. | because: The ticket wants it to save. | suggestion: Call the service.",
            "AB#7 stage=Review round=2 agent= | Review starts, round 2",
            "AB#7 stage=Review round=2 agent=opus | opus found (blocking: false) at '': The name could be shorter. | because: It is read often. | suggestion: Call it Save."
        ]);
    }

    /// <remarks>Nobody gets a mail about the way back, so this is where a person can follow it.</remarks>
    [Test]
    public async Task ExplainWayThroughPerson()
    {
        await using var harness = new RehearsedHarness();
        harness.Agent.AnswerOnce<ReviewReport>(ReviewReports.AskingForPerson);
        await harness.Handle(Tickets.Flagged);
        harness.PullRequests.Answer(new Remark(SettingsValues.Owner, "/request-changes Use red."));

        await harness.Continue();

        (await harness.LogLines("decisions")).Where(line => line.StartsWith("AB#7 stage=Review round=1", StringComparison.Ordinal)).ToArray().ShouldEqual(
        [
            "AB#7 stage=Review round=1 agent= | opus: a person must decide | instead of: none | because: Two colours are possible.",
            "AB#7 stage=Review round=1 agent= | harness: wait for a person | instead of: none | because: - **opus**, who reviewed the change: Two colours are possible.",
            "AB#7 stage=Review round=1 agent= | owner: wants changes | instead of: none | because: Use red."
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
