namespace GMForce.AI.Harness.Tests.Codex.Sources;

/// <param name="Answer">The status OpenAI answers with.</param>
internal sealed record GatewayData(string Address, int Answer, GatewayReply Expected);
