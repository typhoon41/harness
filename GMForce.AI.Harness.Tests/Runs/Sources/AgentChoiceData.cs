using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.Tests.Runs.Sources;

/// <param name="Expected">The agent that does the work.</param>
internal sealed record AgentChoiceData(string Expected, params IReadOnlyList<AgentChoice> Proposed);
