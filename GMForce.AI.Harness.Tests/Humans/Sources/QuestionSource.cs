using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Tests.Host;

namespace GMForce.AI.Harness.Tests.Humans.Sources;

internal static class QuestionSource
{
    public static IEnumerable<TestCaseData> Cases
    {
        get
        {
            yield return Row("about a pull request",
                new QuestionData(harness => harness.Agent.AnswerOnce<ReviewReport>(ReviewReports.AskingForPerson), 2));
            yield return Row("before there is a pull request",
                new QuestionData(harness => harness.Agent.AnswerOnce<ImplementationReport>(AgentOutcomes.GivenUp), 1));
        }
    }

    private static TestCaseData Row(string name, QuestionData data) => new TestCaseData(data).SetArgDisplayNames(name);
}
