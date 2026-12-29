using GMForce.AI.Harness.Codex;
using GMForce.AI.Harness.Tests.Codex.Sources;
using GMForce.AI.Harness.Tests.Host;

namespace GMForce.AI.Harness.Tests.Codex;

internal sealed class CodexSessionFixture
{
    [TestCaseSource(typeof(CodexLineSource), nameof(CodexLineSource.Cases))]
    public void ReadLine(CodexLineData data)
    {
        var entry = CodexSession.Read(data.Line);

        entry.ShouldEqual(data.Expected);
    }
}
