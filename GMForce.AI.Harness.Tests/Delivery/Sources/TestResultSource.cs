using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Tests.Host;
using GMForce.AI.Harness.Tests.Runs.Sources;

namespace GMForce.AI.Harness.Tests.Delivery.Sources;

internal static class TestResultSource
{
    private static HandledTicket Tested => HandledTicket.Merged with { Tests = 1 };

    /// <summary>Every attempt is merged on its own, and the ticket hears about each.</summary>
    private static HandledTicket TestedTwice => new("Completed", true, 2, 2, 2, 2) { Reviews = 2, Merges = 2, Tests = 2 };

    public static IEnumerable<TestCaseData> Cases
    {
        get
        {
            yield return Row("the change works", new GuardrailData(_ => { }, Tested));
            yield return Row("it fails once",
                new GuardrailData(harness => harness.Agent.AnswerOnce<TestReport>(TestReports.Failing), TestedTwice));
            yield return Row("it fails again",
                new GuardrailData(harness => harness.Agent.Asked<TestReport>().Returns(TestReports.Failing), AskedAfter(TestedTwice)));
            yield return Row("the agent wants a person",
                new GuardrailData(harness => harness.Agent.AnswerOnce<TestReport>(TestReports.AskingForPerson), AskedAfter(Tested)));
            yield return Row("the agent could try nothing",
                new GuardrailData(harness => harness.Agent.AnswerOnce<TestReport>(TestReports.Untried), AskedAfter(Tested)));
            yield return Row("nobody wants the ticket any more", new GuardrailData(UnflagAndFail, Tested with { Status = "Failed", IsFlagged = false, Comments = 2 }));
        }
    }

    /// <summary>The question adds one comment on each page.</summary>
    private static HandledTicket AskedAfter(HandledTicket ticket) =>
        ticket with { Status = "Waiting for you", Comments = ticket.Comments + 1, PullRequestComments = 1 };

    private static void UnflagAndFail(RehearsedHarness harness) =>
        harness.Agent.Asked<TestReport>().Invokes(() => harness.Put(Tickets.Unflagged)).Returns(TestReports.Failing);

    private static TestCaseData Row(string name, GuardrailData data) => new TestCaseData(data).SetArgDisplayNames(name);
}
