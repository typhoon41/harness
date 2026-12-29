namespace GMForce.AI.Harness.Tests.Delivery.Sources;

/// <summary>When a run that looks once a minute looks at everything.</summary>
internal static class ThoroughLookSource
{
    public static IEnumerable<TestCaseData> Cases
    {
        get
        {
            yield return Row(new ThoroughLookData(TimeSpan.FromSeconds(61), false));
            yield return Row(new ThoroughLookData(TimeSpan.FromSeconds(599), false));
            yield return Row(new ThoroughLookData(TimeSpan.FromSeconds(600), true));
            yield return Row(new ThoroughLookData(TimeSpan.FromSeconds(659), true));
            yield return Row(new ThoroughLookData(TimeSpan.FromSeconds(660), false));
            yield return Row(new ThoroughLookData(TimeSpan.FromSeconds(1230), true));
        }
    }

    private static TestCaseData Row(ThoroughLookData data) => new TestCaseData(data).SetArgDisplayNames($"after {data.Waited:c}");
}
