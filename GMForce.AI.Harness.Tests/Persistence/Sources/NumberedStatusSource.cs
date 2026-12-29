namespace GMForce.AI.Harness.Tests.Persistence.Sources;

/// <summary>The numbers earlier versions stored for a run's status.</summary>
internal static class NumberedStatusSource
{
    public static IEnumerable<TestCaseData> Cases
    {
        get
        {
            yield return Row("queued", new NumberedStatusData(1, "Jira Estimation Queued False"));
            yield return Row("checking", new NumberedStatusData(2, "Jira Estimation Estimation False"));
            yield return Row("implementing", new NumberedStatusData(3, "Jira Coding Coding False"));
            yield return Row("publishing", new NumberedStatusData(4, "Jira Publishing Publishing False"));
            yield return Row("sent back", new NumberedStatusData(5, "Jira Publishing Sent back False"));
            yield return Row("failed", new NumberedStatusData(6, "Jira Publishing Failed True"));
            yield return Row("completed", new NumberedStatusData(7, "Jira Publishing Completed False"));
            yield return Row("cancelled", new NumberedStatusData(8, "Jira Publishing Cancelled False"));
        }
    }

    private static TestCaseData Row(string name, NumberedStatusData data) => new TestCaseData(data).SetArgDisplayNames(name);
}
