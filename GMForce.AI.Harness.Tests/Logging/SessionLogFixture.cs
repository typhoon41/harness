using GMForce.AI.Harness.Infrastructure.Logging;
using GMForce.AI.Harness.Tests.Host;

namespace GMForce.AI.Harness.Tests.Logging;

internal sealed class SessionLogFixture
{
    [Test]
    public void HideSecretInEveryEntry()
    {
        var log = new FakedLog<SessionLog>();

        new SessionLog(new LogContent(SettingsValues.Secret), log.Logger).Add(
            SessionEntry.Prompt("Implement AB#7"), SessionEntry.ToolResult($"TOKEN={SettingsValues.Secret};", false));

        log.Messages.ShouldEqual(["[Prompt 1/1] Implement AB#7", $"[ToolResult 1/1] TOKEN={LogContent.Mask};"]);
    }
}
