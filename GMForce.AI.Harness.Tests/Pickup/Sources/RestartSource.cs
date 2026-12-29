using GMForce.AI.Harness.Tests.Host;

namespace GMForce.AI.Harness.Tests.Pickup.Sources;

internal static class RestartSource
{
    public static IEnumerable<TestCaseData> Cases
    {
        get
        {
            yield return Row("every ticket has to wait", new RestartData(PickupReports.TakingNone, 0));
            yield return Row("a failed agent", new RestartData(AgentOutcomes.Broken, 1));
        }
    }

    private static TestCaseData Row(string name, RestartData data) => new TestCaseData(data).SetArgDisplayNames(name);
}
