namespace GMForce.AI.Harness.Agents.Settings;

public class StageSettings
{
    /// <summary>The agents that may do the stage. The first one does it when nobody made a valid choice.</summary>
    public IReadOnlyList<string> Agents { get; init; } = [];

    /// <summary>What an agent may use in the stage besides commands that only read.</summary>
    public IReadOnlyList<string> Tools { get; init; } = [];
}
