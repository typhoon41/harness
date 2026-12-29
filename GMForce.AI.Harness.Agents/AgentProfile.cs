namespace GMForce.AI.Harness.Agents;

/// <summary>An agent of the settings, ready for one stage.</summary>
public record AgentProfile(string Name, string Provider, string Model, string Effort, IReadOnlyList<string> Tools);
