namespace GMForce.AI.Harness.Tests.AzureBoards.Sources;

internal static class WorkItemSource
{
    public static IEnumerable<TestCaseData> Cases
    {
        get
        {
            yield return Row("flag alone", new WorkItemData("agent ready", "New", true, ""));
            yield return Row("flag in other case among others", new WorkItemData("web; Agent Ready; urgent", "Active", true, "web; urgent"));
            yield return Row("longer tag with the words", new WorkItemData("not agent ready yet", "New", false, "not agent ready yet"));
            yield return Row("no tags", new WorkItemData("", "New", false, ""));
            yield return Row("closed ticket", new WorkItemData("agent ready", "Closed", false, ""));
        }
    }

    private static TestCaseData Row(string name, WorkItemData data) => new TestCaseData(data).SetArgDisplayNames(name);
}
