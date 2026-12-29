using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Tests.Host;

namespace GMForce.AI.Harness.Tests.Humans;

/// <summary>Questions from the time before there is a pull request. They are asked and answered on the ticket.</summary>
internal sealed class TicketAnswerFixture
{
    [Test]
    public async Task ContinueAfterApproval()
    {
        await using var harness = await WithQuestion();
        harness.Tickets.Answer(new Remark(SettingsValues.Owner, "/approve"));

        await harness.Continue();

        (await HandledTicket.Read(harness)).ShouldEqual(HandledTicket.Published with { Comments = 2, Implementations = 2 });
    }

    /// <remarks>A comment without a prefix belongs to the ticket and changes it, so the run starts over together with the answer.</remarks>
    [Test]
    public async Task KeepAnswerForEditedTicket()
    {
        await using var harness = await WithQuestion();
        harness.Put(Tickets.Edited);
        harness.Tickets.Answer(new Remark(SettingsValues.Owner, "/approve Skip the icon."));

        await harness.Continue();

        Assert.That(harness.Agent.Implementations()[1].Prompt, Does.Contain("Skip the icon.").And.Contain(Tickets.Edited.Sections[0].Text));
    }

    private static async Task<RehearsedHarness> WithQuestion()
    {
        var result = new RehearsedHarness();
        result.Agent.AnswerOnce<ImplementationReport>(AgentOutcomes.GivenUp);
        await result.Handle(Tickets.Flagged);
        return result;
    }
}
