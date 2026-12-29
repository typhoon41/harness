using GMForce.AI.Harness.Agents;

namespace GMForce.AI.Harness.Tests.Pickup.Sources;

/// <param name="Answer">What the agent answers when it may choose between AB#8 and AB#9.</param>
/// <param name="Expected">The references of all runs afterwards. There was one for AB#7 before.</param>
internal sealed record PickupData(AgentOutcome Answer, IReadOnlyList<string> Expected);
