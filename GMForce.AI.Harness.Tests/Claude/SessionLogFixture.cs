using GMForce.AI.Harness.Infrastructure.Claude;
using GMForce.AI.Harness.Infrastructure.Logging;
using GMForce.AI.Harness.Tests.Claude.Sources;
using GMForce.AI.Harness.Tests.Host;

namespace GMForce.AI.Harness.Tests.Claude;

internal sealed class SessionLogFixture
{
    [TestCaseSource(typeof(SessionLineSource), nameof(SessionLineSource.Cases))]
    public void LogWholeLine(SessionLineData data)
    {
        var log = new FakedLog<SessionLog>();

        new SessionLog(new LogContent(SettingsValues.Secret), log.Logger).Add(data.Line);

        log.Messages.ShouldEqual(data.Expected);
    }

    [Test]
    public void LogPrompt()
    {
        var log = new FakedLog<SessionLog>();

        new SessionLog(new LogContent(SettingsValues.Secret), log.Logger).Ask("Implement AB#7");

        log.Messages.ShouldEqual(["[Prompt 1/1] Implement AB#7"]);
    }
}
