using GMForce.AI.Harness.Tests.Host;

namespace GMForce.AI.Harness.Tests.Codex.Sources;

internal static class GatewaySource
{
    private const string Received = $"/v1/responses Bearer {SettingsValues.Secret} a prompt";

    public static IEnumerable<TestCaseData> Cases
    {
        get
        {
            yield return Row("answer", new GatewayData("/openai/v1/responses", 200, new GatewayReply(200, Received, false)));
            yield return Row("shortened history", new GatewayData("/openai/v1/responses/compact", 200,
                new GatewayReply(200, $"/v1/responses/compact Bearer {SettingsValues.Secret} a prompt", false)));
            yield return Row("no budget", new GatewayData("/openai/v1/responses", 429, new GatewayReply(429, Received, true)));
            yield return Row("no capacity", new GatewayData("/openai/v1/responses", 503, new GatewayReply(503, Received, true)));
            yield return Row("bad key", new GatewayData("/openai/v1/responses", 401, new GatewayReply(401, Received, false)));
            yield return Row("another service of OpenAI", new GatewayData("/openai/v1/files", 200, new GatewayReply(404, "", false)));
        }
    }

    private static TestCaseData Row(string name, GatewayData data) => new TestCaseData(data).SetArgDisplayNames(name);
}
