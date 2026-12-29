using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Tests.Host;

namespace GMForce.AI.Harness.Tests.Runs.Sources;

internal static class ActivitySource
{
    public static IEnumerable<TestCaseData> Cases
    {
        get
        {
            yield return Row("nothing special", TicketRuns.Estimated(7), null);
            yield return Row("a check", WaitingForCheck, "Waits for the build");
            yield return Row("an answer on the ticket", TicketRuns.Waiting(7), "Answer on the ticket, and start with /approve or /request-changes.");
            yield return Row("an answer on the pull request", WaitingOnPullRequest,
                "Answer on the pull request, and start with /approve or /request-changes.");
        }
    }

    private static TicketRun WaitingForCheck
    {
        get
        {
            var result = TicketRuns.Estimated(7);
            result.Await("the build", result.State.CreatedAt);
            return result;
        }
    }

    private static TicketRun WaitingOnPullRequest
    {
        get
        {
            var result = TicketRuns.Waiting(7);
            result.Publish(new Uri("https://github.example/pull/1"), ChangeSets.Head);
            return result;
        }
    }

    private static TestCaseData Row(string name, TicketRun run, string? expected) =>
        new TestCaseData(new ActivityData(run, expected)).SetArgDisplayNames(name);
}
