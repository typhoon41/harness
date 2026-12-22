using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Tests.Host;
using GMForce.AI.Harness.Tests.Runs.Sources;

namespace GMForce.AI.Harness.Tests.Runs;

internal sealed class GuardrailFixture
{
    private static readonly Dictionary<string, string?> Settings = new()
    {
        ["Harness:Claude:MaximumRepairRounds"] = $"{GuardrailSource.RepairRounds}",
        ["Harness:Repository:VerificationCommands:0"] = GuardrailSource.Verification
    };

    [TestCaseSource(typeof(GuardrailSource), nameof(GuardrailSource.Cases))]
    public async Task HandleTicketAsExpected(GuardrailData data)
    {
        await using var harness = new RehearsedHarness(Settings);
        data.Arrange(harness);

        await harness.Handle(Tickets.Flagged);

        (await HandledTicket.Read(harness)).ShouldEqual(data.Expected);
    }

    [Test]
    public async Task NeverTakeAnUnflaggedTicket()
    {
        await using var harness = new RehearsedHarness(Settings);

        await harness.Handle(Tickets.Unflagged);

        (await HandledTicket.Read(harness)).ShouldEqual(new HandledTicket("None", false, 0, 0, 0, 0));
    }

    [Test]
    public async Task CheckEditedTicketAgain()
    {
        await using var harness = new RehearsedHarness(Settings);
        _ = harness.Claude.Asked<ReadinessVerdict>().Invokes(() => harness.Put(Tickets.Edited)).Returns(ClaudeOutcomes.Ready);

        await harness.Handle(Tickets.Flagged);

        harness.Claude.Requests().Select(request => request.Answer.Name).ToArray()
            .ShouldEqual([nameof(ReadinessVerdict), nameof(ReadinessVerdict), nameof(ImplementationReport)]);
    }

    [Test]
    public async Task PushOnlyTheCheckedCommit()
    {
        await using var harness = new RehearsedHarness(Settings);

        await harness.Handle(Tickets.Flagged);

        harness.Workspace.CallsTo(nameof(IWorkspace.Push)).Select(call => $"{call.Arguments[1]} to {call.Arguments[0]}").ToArray()
            .ShouldEqual([$"{ChangeSets.Valid.Head} to agent/7-add-a-button"]);
    }

    [Test]
    public async Task NameEveryGapInTheComment()
    {
        await using var harness = new RehearsedHarness(Settings);
        harness.Claude.AnswerOnce<ReadinessVerdict>(ClaudeOutcomes.NotReady);

        await harness.Handle(Tickets.Flagged);

        Assert.That(harness.Tickets.Comments().Single(), Does.Contain(ClaudeOutcomes.Gap.What)
            .And.Contain(ClaudeOutcomes.Gap.Why).And.Contain(ClaudeOutcomes.Gap.Suggestion));
    }
}
