namespace GMForce.AI.Harness.Tests.Codex.Sources;

/// <param name="Home">Of the user the agent has to run as.</param>
internal sealed record CodexUserData(string Home, params IReadOnlyList<string> Tools);
