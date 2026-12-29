namespace GMForce.AI.Harness.Tests.Pickup.Sources;

/// <summary>What may happen with three places.</summary>
internal static class GateSource
{
    public static IEnumerable<TestCaseData> Cases
    {
        get
        {
            yield return Row("free places", new GateData([(0, 0), (2, 0)], [true, true]));
            yield return Row("no free place", new GateData([(3, 0), (2, 0)], [false, true]));
            yield return Row("runs that wait take no place", new GateData([(0, 0), (2, 3)], [true, true]));
            yield return Row("no free place and nobody waits", new GateData([(4, 0)], [false]));
            yield return Row("closes above three that wait and opens below",
                new GateData([(0, 0), (0, 3), (0, 4), (0, 3), (0, 2), (0, 3)], [true, true, false, false, true, true]));
            yield return Row("stays closed after a restart until fewer than three wait",
                new GateData([(0, 3), (0, 2), (0, 3)], [false, true, true]));
        }
    }

    private static TestCaseData Row(string name, GateData data) => new TestCaseData(data).SetArgDisplayNames(name);
}
