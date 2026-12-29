namespace GMForce.AI.Harness.StandIn.Scenario;

/// <summary>When the allowance runs out, once, in the middle of the work on a ticket.</summary>
/// <param name="IsCoding">False for an interrupted review.</param>
/// <param name="Step">How many answers the agent has got before.</param>
internal sealed record Interruption(bool IsCoding, int Step);
