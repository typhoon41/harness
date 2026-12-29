namespace GMForce.AI.Harness.Tests.Codex;

/// <param name="Received">What reached OpenAI: address, login and content. Empty when nothing did.</param>
/// <param name="IsRefused">What the pass says afterwards.</param>
internal sealed record GatewayReply(int Status, string Received, bool IsRefused);
