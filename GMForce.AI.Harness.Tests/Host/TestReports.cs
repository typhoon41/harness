using GMForce.AI.Harness.Agents;
using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.Tests.Host;

/// <summary>What the testing agent can answer.</summary>
internal static class TestReports
{
    public static TestFailure Failure => new("The button saves.", "Status 500.", "Press the button.");

    public static AgentOutcome Passing => Answer("It works.", ["Pressed the button, and it saved."], []);

    public static AgentOutcome Failing => Answer("It does not save.", ["Pressed the button, and it failed."], [Failure]);

    public static AgentOutcome Untried => Answer("There was no answer.", [], []);

    public static AgentOutcome AskingForPerson =>
        new AgentAnswer(new TestReport("Half of it works.", ["Opened the page."], [], "Somebody has to log in.", []), 0.3m);

    private static AgentAnswer Answer(string summary, IReadOnlyList<string> tried, IReadOnlyList<TestFailure> failures) =>
        new(new TestReport(summary, tried, failures, "", []), 0.3m);
}
