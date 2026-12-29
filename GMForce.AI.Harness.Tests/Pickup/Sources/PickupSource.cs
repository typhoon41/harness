using GMForce.AI.Harness.Tests.Host;

namespace GMForce.AI.Harness.Tests.Pickup.Sources;

internal static class PickupSource
{
    public static IEnumerable<TestCaseData> Cases
    {
        get
        {
            yield return Row("the more urgent one", new PickupData(PickupReports.Taking("AB#8"), ["AB#7", "AB#8"]));
            yield return Row("the one without a conflict", new PickupData(PickupReports.Taking("AB#9"), ["AB#7", "AB#9"]));
            yield return Row("spelled as in the list", new PickupData(PickupReports.Taking("[AB#9]"), ["AB#7", "AB#9"]));
            yield return Row("none", new PickupData(PickupReports.TakingNone, ["AB#7"]));
            yield return Row("one without the flag", new PickupData(PickupReports.Taking("AB#5"), ["AB#7"]));
            yield return Row("one in progress", new PickupData(PickupReports.Taking("AB#7"), ["AB#7"]));
            yield return Row("a failed agent", new PickupData(AgentOutcomes.Broken, ["AB#7"]));
        }
    }

    private static TestCaseData Row(string name, PickupData data) => new TestCaseData(data).SetArgDisplayNames(name);
}
