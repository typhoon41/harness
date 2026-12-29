namespace GMForce.AI.Harness.Agents;

/// <summary>An agent ended without a usable answer. The reason is safe to show on the ticket.</summary>
public class AgentFailedException(string reason) : Exception(reason);
