namespace GMForce.AI.Harness.Tests.Host;

public static class WholeObjectAssertions
{
    public static void ShouldEqual<T>(this T actual, T expected) =>
        Assert.That(actual, Is.EqualTo(expected).UsingPropertiesComparer());
}
