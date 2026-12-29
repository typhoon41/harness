namespace GMForce.AI.Harness.Agents;

/// <param name="Name">What the settings call the person.</param>
/// <param name="GitHub">The account on GitHub.</param>
/// <param name="Tracker">The account on the ticket source.</param>
public record Person(string Name, string GitHub, string Tracker);
