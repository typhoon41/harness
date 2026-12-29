using GMForce.AI.Harness.Agents;
using GMForce.AI.Harness.Tests.Host;

namespace GMForce.AI.Harness.Tests.Codex;

internal sealed class CodexClientFixture
{
    private const string Fresh = "Answer --json 0";
    private const string Resumed = "Answer resume 0";
    private readonly FakedCodex _codex = new();

    [OneTimeTearDown]
    public void RemoveFolder() => _codex.Dispose();

    [Test]
    public async Task ContinueOwnThread()
    {
        var session = AgentSession.Create();

        string[] outcomes = [await _codex.Run(session), await _codex.Run(session with { Exists = true })];

        outcomes.ShouldEqual([Fresh, Resumed]);
    }

    [Test]
    public async Task StartOverWithoutThread()
    {
        var session = new AgentSession(Guid.NewGuid(), true);
        _codex.Remember(session, "lost-thread");

        var outcome = await _codex.Run(session);

        outcome.ShouldEqual(Fresh);
    }
}
