using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Tests.Host;
using GMForce.AI.Harness.Tests.Reviews.Sources;
using GMForce.AI.Harness.Tests.Runs.Sources;

namespace GMForce.AI.Harness.Tests.Reviews;

/// <summary>When a person becomes mandatory, and what that person is told.</summary>
internal sealed class EscalationFixture
{
    [TestCaseSource(typeof(EscalationSource), nameof(EscalationSource.Cases))]
    public async Task WaitForPerson(GuardrailData data)
    {
        await using var harness = new RehearsedHarness(ReviewSettings.TwoReviewers);
        data.Arrange(harness);

        await harness.Handle(Tickets.Flagged);

        (await HandledTicket.Read(harness)).ShouldEqual(data.Expected);
    }

    [Test]
    public async Task ShowWhatEveryAgentFound()
    {
        await using var harness = new RehearsedHarness(ReviewSettings.TwoReviewers);
        harness.Agent.AnswerOnce<Estimate>(ReviewSettings.BothReviewers);
        harness.Agent.Asked<ReviewReport>().ReturnsNextFromSequence(ReviewReports.Refusing, ReviewReports.AskingForPerson);

        await harness.Handle(Tickets.Flagged);

        Assert.That(harness.PullRequests.Comments().Single(), Does.StartWith($"@{SettingsValues.Owner} ")
            .And.Contain("**haiku**, who reviewed the change: Two colours are possible.")
            .And.Contain("**Review by opus:** It does not work.").And.Contain(ReviewReports.Mistake.What).And.Contain("**Review by haiku:** It is fine."));
    }

    /// <remarks>
    /// The harness writes with its owner's account, so a mention would call a stranger in the owner's name. This is a pattern, because
    /// the plain text constraints overlook the invisible character that breaks the mention.
    /// </remarks>
    [Test]
    public async Task CallNobodyElseByName()
    {
        await using var harness = new RehearsedHarness();
        harness.Agent.AnswerOnce<ReviewReport>(ReviewReports.Because("Ask @somebody <!-- hidden"));

        await harness.Handle(Tickets.Flagged);

        Assert.That(harness.PullRequests.Comments().Single(), Does.Not.Match("@somebody|<!--"));
    }
}
