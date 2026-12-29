using GMForce.AI.Harness.Agents;
using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Tests.Host;
using GMForce.AI.Harness.Tests.Runs.Sources;

namespace GMForce.AI.Harness.Tests.Reviews.Sources;

internal static class EscalationSource
{
    public static IEnumerable<TestCaseData> Cases
    {
        get
        {
            yield return Row("the reviewer asks",
                new GuardrailData(harness => harness.Agent.AnswerOnce<ReviewReport>(ReviewReports.AskingForPerson), HandledTicket.Asked));
            yield return Row("one of two reviewers asks",
                new GuardrailData(AskOneOfTwo, HandledTicket.Asked with { Reviews = 2 }));
            yield return Row("the coding agent asks about an accepted change",
                new GuardrailData(harness => harness.Agent.AnswerOnce<ImplementationReport>(AgentOutcomes.Concerned), HandledTicket.Asked));
            yield return Row("the agents never agree",
                new GuardrailData(harness => harness.Agent.Asked<ReviewReport>().Returns(ReviewReports.Refusing),
                    HandledTicket.Asked with { Implementations = 3, Pushes = 3, Reviews = 3 }));
            yield return Row("the rework is given up",
                new GuardrailData(harness => FailRework(harness, AgentOutcomes.GivenUp), HandledTicket.Asked with { Implementations = 2 }));
            yield return Row("the rework finds a gap",
                new GuardrailData(harness => FailRework(harness, AgentOutcomes.Blocked), HandledTicket.Asked with { Implementations = 2 }));
        }
    }

    private static void AskOneOfTwo(RehearsedHarness harness)
    {
        harness.Agent.AnswerOnce<Estimate>(ReviewSettings.BothReviewers);
        harness.Agent.AnswerOnce<ReviewReport>(ReviewReports.AskingForPerson);
    }

    private static void FailRework(RehearsedHarness harness, AgentOutcome outcome)
    {
        harness.Agent.AnswerOnce<ReviewReport>(ReviewReports.Refusing);
        harness.Agent.Asked<ImplementationReport>().ReturnsNextFromSequence(AgentOutcomes.Finished, outcome);
    }

    private static TestCaseData Row(string name, GuardrailData data) => new TestCaseData(data).SetArgDisplayNames(name);
}
