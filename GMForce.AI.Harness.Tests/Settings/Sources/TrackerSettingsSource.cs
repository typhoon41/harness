namespace GMForce.AI.Harness.Tests.Settings.Sources;

internal static class TrackerSettingsSource
{
    public static IEnumerable<TestCaseData> Cases
    {
        get
        {
            yield return Row(new TrackerSettingsData("AzureBoards", ["Harness:AzureBoards:Project", "Harness:AzureBoards:Url"]));
            yield return Row(new TrackerSettingsData("Jira", ["Harness:Jira:Email", "Harness:Jira:Project", "Harness:Jira:Url"]));
        }
    }

    private static TestCaseData Row(TrackerSettingsData data) => new TestCaseData(data).SetArgDisplayNames(data.Source);
}
