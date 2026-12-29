using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Tests.Host;

namespace GMForce.AI.Harness.Tests.Reviews;

/// <summary>What happens to a published change when the ticket is edited or the harness restarts before the agents have settled it.</summary>
internal sealed class InterruptedReviewFixture
{
    /// <remarks>Starting over would throw away the branch of an open pull request.</remarks>
    [Test]
    public async Task KeepPublishedWorkForEditedTicket()
    {
        await using var harness = await AfterEditDuringReview();

        var work = harness.Workspace.CallsTo(nameof(IWorkspace.Remove)).Length;

        (await HandledTicket.Read(harness), work).ShouldEqual((HandledTicket.Published with { Implementations = 2, Pushes = 2, Reviews = 2 }, 2));
    }

    [Test]
    public async Task KeepFindingsForEditedTicket()
    {
        await using var harness = await AfterEditDuringReview();

        Assert.That(harness.Agent.Implementations()[1].Prompt,
            Does.Contain(ReviewReports.Mistake.What).And.Contain(Tickets.Edited.Sections[0].Text));
    }

    [Test]
    public async Task KeepFindingsAcrossRestart()
    {
        await using var harness = new RehearsedHarness();
        await StopDuringRework(harness);
        await using var restarted = harness.Restarted();

        await restarted.Handle(Tickets.Flagged);

        Assert.That(restarted.Agent.Implementations().Single().Prompt, Does.Contain(ReviewReports.Mistake.What));
    }

    private static async Task<RehearsedHarness> AfterEditDuringReview()
    {
        var result = new RehearsedHarness();
        _ = result.Agent.Asked<ReviewReport>().Invokes(() => result.Put(Tickets.Edited)).Returns(ReviewReports.Refusing).Once();
        await result.Handle(Tickets.Flagged);
        return result;
    }

    /// <summary>The harness is shut down while the coding agent solves the findings.</summary>
    private static async Task StopDuringRework(RehearsedHarness harness)
    {
        using var shutdown = new CancellationTokenSource();
        harness.Agent.AnswerOnce<ReviewReport>(ReviewReports.Refusing);
        _ = harness.Agent.Asked<ImplementationReport>().Returns(AgentOutcomes.Finished).Once()
            .Then.Invokes(shutdown.Cancel).ThrowsAsync(new OperationCanceledException(shutdown.Token));
        harness.Put(Tickets.Flagged);
        await harness.TakeFlagged();
        await harness.WorkAll(shutdown.Token).ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
    }
}
