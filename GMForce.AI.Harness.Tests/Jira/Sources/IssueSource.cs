namespace GMForce.AI.Harness.Tests.Jira.Sources;

internal static class IssueSource
{
    public static IEnumerable<TestCaseData> Cases
    {
        get
        {
            yield return Row("label alone", new IssueData(["Agent-Ready"], "To Do", true, ["Agent-Ready"]));
            yield return Row("label in other case among others", new IssueData(["web", "agent-ready"], "To Do", true, ["agent-ready"]));
            yield return Row("longer label", new IssueData(["Not-Agent-Ready"], "To Do", false, []));
            yield return Row("no labels", new IssueData([], "To Do", false, []));
            yield return Row("closed ticket", new IssueData(["Agent-Ready"], "done", false, ["Agent-Ready"]));
        }
    }

    private static TestCaseData Row(string name, IssueData data) => new TestCaseData(data).SetArgDisplayNames(name);
}
