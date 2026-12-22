using GMForce.AI.Harness.Domain.Claude;
using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Tests.Host;

namespace GMForce.AI.Harness.Tests.Runs.Sources;

internal static class GuardrailSource
{
    public const string Verification = "npm test";
    public const int RepairRounds = 2;

    public static IEnumerable<TestCaseData> Cases
    {
        get
        {
            yield return Row("a clear ticket is published", new GuardrailData(_ => { }, HandledTicket.Published));
            yield return Row("a vague ticket is sent back",
                new GuardrailData(harness => harness.Claude.AnswerOnce<ReadinessVerdict>(ClaudeOutcomes.NotReady), HandledTicket.SentBack));
            yield return Row("ready with gaps is not ready",
                new GuardrailData(harness => harness.Claude.AnswerOnce<ReadinessVerdict>(ClaudeOutcomes.ReadyWithGaps), HandledTicket.SentBack));
            yield return Row("a refusal without a reason never starts work",
                new GuardrailData(harness => harness.Claude.AnswerOnce<ReadinessVerdict>(ClaudeOutcomes.RefusedWithoutReason), HandledTicket.Failed));
            yield return Row("a missing verdict never starts work",
                new GuardrailData(harness => harness.Claude.AnswerOnce<ReadinessVerdict>(ClaudeOutcomes.Broken), HandledTicket.Failed));
            yield return Row("a gap found during the work sends it back",
                new GuardrailData(harness => harness.Claude.AnswerOnce<ImplementationReport>(ClaudeOutcomes.Blocked), HandledTicket.SentBack with { Implementations = 1 }));
            yield return Row("work that is given up is not published",
                new GuardrailData(harness => harness.Claude.AnswerOnce<ImplementationReport>(ClaudeOutcomes.GivenUp), HandledTicket.Failed with { Implementations = 1 }));
            yield return Row("a branch that exists already is not touched",
                new GuardrailData(harness => A.CallTo(() => harness.Workspace.IsPublished("agent/7-add-a-button", A<CancellationToken>._)).Returns(true),
                    HandledTicket.Failed));
            yield return Row("a ticket unflagged during the check is dropped",
                new GuardrailData(harness => UnflagDuring<ReadinessVerdict>(harness, ClaudeOutcomes.Ready), HandledTicket.Cancelled));
            yield return Row("a ticket unflagged during the work is not pushed",
                new GuardrailData(harness => UnflagDuring<ImplementationReport>(harness, ClaudeOutcomes.Finished),
                    HandledTicket.Cancelled with { Implementations = 1 }));
            yield return Row("a wrong change is repaired",
                new GuardrailData(harness => A.CallTo(() => harness.Workspace.Collect(A<Worktree>._, A<CancellationToken>._)).Returns(ChangeSets.Empty).Once(),
                    HandledTicket.Published with { Implementations = 2 }));
            yield return Row("a wrong pull request title is repaired",
                new GuardrailData(harness => harness.Claude.AnswerOnce<ImplementationReport>(ClaudeOutcomes.Report("Button")),
                    HandledTicket.Published with { Implementations = 2 }));
            yield return Row("a failed verification is repaired",
                new GuardrailData(harness => FailVerification(harness, 1), HandledTicket.Published with { Implementations = 2 }));
            yield return Row("a change that stays wrong is not pushed",
                new GuardrailData(harness => FailVerification(harness, int.MaxValue),
                    HandledTicket.Failed with { Implementations = 1 + RepairRounds }));
        }
    }

    private static void UnflagDuring<TAnswer>(RehearsedHarness harness, ClaudeOutcome outcome) =>
        _ = harness.Claude.Asked<TAnswer>().Invokes(() => harness.Put(Tickets.Unflagged)).Returns(outcome);

    private static void FailVerification(RehearsedHarness harness, int times) =>
        _ = A.CallTo(() => harness.Workspace.Execute(A<Worktree>._, Verification, A<CancellationToken>._))
            .Returns(new CommandResult(Verification, false, "Failed")).NumberOfTimes(times);

    private static TestCaseData Row(string name, GuardrailData data) => new TestCaseData(data).SetArgDisplayNames(name);
}
