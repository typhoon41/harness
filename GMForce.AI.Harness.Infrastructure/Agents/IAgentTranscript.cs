using GMForce.AI.Harness.Infrastructure.Logging;

namespace GMForce.AI.Harness.Infrastructure.Agents;

/// <summary>Collects what matters from the lines an agent's program prints while it works.</summary>
public interface IAgentTranscript
{
    /// <summary>The rules the agent picked up. A change made without the matching ones is worth a second look.</summary>
    IReadOnlyList<string> LoadedSkills { get; }

    /// <summary>Tools the agent asked for and was refused, so the tool list in the settings can be completed.</summary>
    IReadOnlyList<string> RefusedTools { get; }

    /// <summary>Reads a line and returns what the agent is doing, when the line tells.</summary>
    string? Add(string line);

    /// <summary>What the line says, as the session log shows it.</summary>
    IReadOnlyList<SessionEntry> Read(string line);
}
