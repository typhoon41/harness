using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Tests.Host;
using GMForce.AI.Harness.Tests.Runs.Sources;

namespace GMForce.AI.Harness.Tests.Runs;

public class GuardrailFixture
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
        harness.Claude.Meanwhile = _ => harness.Tickets.Put(Tickets.Edited);

        await harness.Handle(Tickets.Flagged);

        harness.Claude.Requests.Select(request => request.Answer.Name).ToArray()
            .ShouldEqual([nameof(ReadinessVerdict), nameof(ReadinessVerdict), nameof(ImplementationReport)]);
    }

    [Test]
    public async Task PushOnlyTheCheckedCommit()
    {
        await using var harness = new RehearsedHarness(Settings);

        await harness.Handle(Tickets.Flagged);

        harness.Workspace.Pushed.ShouldEqual([$"{ChangeSets.Valid.Head} to agent/7-add-a-button"]);
    }

    [Test]
    public async Task NameEveryGapInTheComment()
    {
        await using var harness = new RehearsedHarness(Settings);
        harness.Claude.Verdicts.Enqueue(ClaudeOutcomes.NotReady);

        await harness.Handle(Tickets.Flagged);

        Assert.That(harness.Tickets.Comments.Values.Single(), Does.Contain(ClaudeOutcomes.Gap.What)
            .And.Contain(ClaudeOutcomes.Gap.Why).And.Contain(ClaudeOutcomes.Gap.Suggestion));
    }
}
