using FakeItEasy.Core;

namespace GMForce.AI.Harness.Tests.Host;

/// <summary>Reads back what a fake was asked to do.</summary>
internal static class FakeCalls
{
    private const string Comment = "Comment";

    public static IFakeObjectCall[] CallsTo(this object fake, string member) =>
        [.. Fake.GetCalls(fake).Where(call => call.Method.Name == member)];

    /// <summary>The comments on a faked board or pull request page. Like the real one it keeps one per key, the latest.</summary>
    public static string[] Comments(this object page) =>
        [.. page.CallsTo(Comment).GroupBy(call => (call.Arguments[0], call.Arguments[1])).Select(calls => $"{calls.Last().Arguments[2]}")];

    public static string[] CommentKeys(this object page) => [.. page.CallsTo(Comment).Select(call => $"{call.Arguments[1]}")];

    public static bool HasComment(this object page, string key) => page.CallsTo(Comment).Any(call => key.Equals(call.Arguments[1]));
}
