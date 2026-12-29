using GMForce.AI.Harness.Claude;
using GMForce.AI.Harness.Infrastructure.Logging;
using GMForce.AI.Harness.Tests.Claude.Sources;
using GMForce.AI.Harness.Tests.Host;

namespace GMForce.AI.Harness.Tests.Claude;

internal sealed class ClaudeSessionFixture
{
    [TestCaseSource(typeof(SessionLineSource), nameof(SessionLineSource.Cases))]
    public void LogWholeLine(SessionLineData data)
    {
        var log = new FakedLog<SessionLog>();

        new SessionLog(new LogContent(SettingsValues.Secret), log.Logger).Add(ClaudeSession.Read(data.Line));

        log.Messages.ShouldEqual(data.Expected);
    }
}
