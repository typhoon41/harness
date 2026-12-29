using GMForce.AI.Harness.Tests.Codex.Sources;
using GMForce.AI.Harness.Tests.Host;

namespace GMForce.AI.Harness.Tests.Codex;

internal sealed class OpenAiGatewayFixture
{
    private const string Responses = "/openai/v1/responses";

    [TestCaseSource(typeof(GatewaySource), nameof(GatewaySource.Cases))]
    public async Task ReplacePassByKey(GatewayData data)
    {
        await using var host = await GatewayHost.Start(data.Answer);
        using var pass = host.IssuePass();

        var reply = await host.Post(data.Address, pass);

        reply.ShouldEqual(data.Expected);
    }

    [Test]
    public async Task RefusePassOfEndedSession()
    {
        await using var host = await GatewayHost.Start(200);
        var pass = host.IssuePass();
        pass.Dispose();

        var reply = await host.Post(Responses, pass);

        reply.ShouldEqual(new GatewayReply(401, "", false));
    }

    /// <remarks>Codex tries every other refusal of its WebSocket again and again before it uses ordinary requests.</remarks>
    [Test]
    public async Task RefuseWebSocketAtOnce()
    {
        await using var host = await GatewayHost.Start(200);
        using var pass = host.IssuePass();

        var reply = await host.Get(Responses, pass);

        reply.ShouldEqual(new GatewayReply(426, "", false));
    }
}
