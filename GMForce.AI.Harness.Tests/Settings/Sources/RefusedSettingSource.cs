namespace GMForce.AI.Harness.Tests.Settings.Sources;

internal static class RefusedSettingSource
{
    public static IEnumerable<TestCaseData> Cases
    {
        get
        {
            yield return Row("empty label", new RefusedSettingData("Tickets:ReadyLabel", ""));
            yield return Row("two tags", new RefusedSettingData("Tickets:ReadyLabel", "one;two"));
            yield return Row("Jira label with a space", new RefusedSettingData("Tickets:ReadyLabel", "agent ready", "Jira"));
            yield return Row("unknown tracker", new RefusedSettingData("Tickets:Source", "Trello", "Trello"));
            yield return Row("tag under its old name", new RefusedSettingData("AzureBoards:ReadyTag", "agent ready"));
            yield return Row("token under its old name", new RefusedSettingData("AzureBoards:Token", "a token"));
            yield return Row("old name with Jira", new RefusedSettingData("AzureBoards:ReadyTag", "agent ready", "Jira"));
        }
    }

    private static TestCaseData Row(string name, RefusedSettingData data) => new TestCaseData(data).SetArgDisplayNames(name);
}
