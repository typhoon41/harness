using FakeItEasy.Core;

namespace GMForce.AI.Harness.Tests.Host;

/// <summary>Reads back what a fake was asked to do.</summary>
internal static class FakeCalls
{
    public static IFakeObjectCall[] CallsTo(this object fake, string member) =>
        [.. Fake.GetCalls(fake).Where(call => call.Method.Name == member)];
}
