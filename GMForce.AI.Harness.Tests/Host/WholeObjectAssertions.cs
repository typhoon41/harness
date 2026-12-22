namespace GMForce.AI.Harness.Tests.Host;

internal static class WholeObjectAssertions
{
    public static void ShouldEqual<T>(this T actual, T expected) =>
        Assert.That(actual, Is.EqualTo(expected).UsingPropertiesComparer());

    public static Task ShouldThrow<TException>(this Func<Task> act) where TException : Exception =>
        Assert.ThatAsync(act, Throws.TypeOf<TException>());
}
