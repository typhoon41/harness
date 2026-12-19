using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Tests.Host;

namespace GMForce.AI.Harness.Tests.Runs.Sources;

public static class GuardrailSource
{
    public const string Verification = "npm test";
    public const int RepairRounds = 2;

    public static IEnumerable<TestCaseData> Cases
    {
        get
        {
            yield return Row("a clear ticket is published", new GuardrailData(_ => { }, HandledTicket.Published));
            yield return Row("a vague ticket is sent back",
                new GuardrailData(harness => harness.Claude.Verdicts.Enqueue(ClaudeOutcomes.NotReady), HandledTicket.SentBack));
            yield return Row("ready with gaps is not ready",
                new GuardrailData(harness => harness.Claude.Verdicts.Enqueue(ClaudeOutcomes.ReadyWithGaps), HandledTicket.SentBack));
            yield return Row("a refusal without a reason never starts work",
                new GuardrailData(harness => harness.Claude.Verdicts.Enqueue(ClaudeOutcomes.RefusedWithoutReason), HandledTicket.Failed));
            yield return Row("a missing verdict never starts work",
                new GuardrailData(harness => harness.Claude.Verdicts.Enqueue(ClaudeOutcomes.Broken), HandledTicket.Failed));
            yield return Row("a gap found during the work sends it back",
                new GuardrailData(harness => harness.Claude.Reports.Enqueue(ClaudeOutcomes.Blocked), HandledTicket.SentBack with { Implementations = 1 }));
            yield return Row("work that is given up is not published",
                new GuardrailData(harness => harness.Claude.Reports.Enqueue(ClaudeOutcomes.GivenUp), HandledTicket.Failed with { Implementations = 1 }));
            yield return Row("a branch that exists already is not touched",
                new GuardrailData(harness => harness.Workspace.PublishedBranches.Add("agent/7-add-a-button"), HandledTicket.Failed));
            yield return Row("a ticket unflagged during the check is dropped",
                new GuardrailData(harness => harness.Claude.Meanwhile = _ => harness.Tickets.Put(Tickets.Unflagged), HandledTicket.Cancelled));
            yield return Row("a ticket unflagged during the work is not pushed",
                new GuardrailData(harness => harness.Claude.Meanwhile = request => Unflag(harness, request.Answer),
                    HandledTicket.Cancelled with { Implementations = 1 }));
            yield return Row("a wrong change is repaired",
                new GuardrailData(harness => harness.Workspace.Changes.Enqueue(ChangeSets.Empty), HandledTicket.Published with { Implementations = 2 }));
            yield return Row("a wrong pull request title is repaired",
                new GuardrailData(harness => harness.Claude.Reports.Enqueue(ClaudeOutcomes.Report("Button")), HandledTicket.Published with { Implementations = 2 }));
            yield return Row("a failed verification is repaired",
                new GuardrailData(harness => harness.Workspace.FailingCommands[Verification] = 1, HandledTicket.Published with { Implementations = 2 }));
            yield return Row("a change that stays wrong is not pushed",
                new GuardrailData(harness => harness.Workspace.FailingCommands[Verification] = int.MaxValue,
                    HandledTicket.Failed with { Implementations = 1 + RepairRounds }));
        }
    }

    private static void Unflag(RehearsedHarness harness, Type answer)
    {
        if (answer == typeof(ImplementationReport))
        {
            harness.Tickets.Put(Tickets.Unflagged);
        }
    }

    private static TestCaseData Row(string name, GuardrailData data) => new TestCaseData(data).SetArgDisplayNames(name);
}
