namespace GMForce.AI.Harness.Agents.Settings;

public class StageSettings
{
    /// <summary>Switches a stage off without losing its settings. Only a stage that runs can do without may be off.</summary>
    public bool Enabled { get; init; } = true;

    /// <summary>The agents that may do the stage. The first one does it when nobody made a valid choice.</summary>
    public IReadOnlyList<string> Agents { get; init; } = [];

    /// <summary>What an agent may use in the stage besides commands that only read.</summary>
    public IReadOnlyList<string> Tools { get; init; } = [];

    /// <summary>Who is asked when the stage needs a person. Nobody else's answer counts.</summary>
    public IReadOnlyList<string> Humans { get; init; } = [];

    /// <summary>At most this many agents do the stage side by side.</summary>
    public int Reviewers { get; init; } = 1;

    /// <summary>After this many rounds without an agreement a person has to decide.</summary>
    public int MaximumRounds { get; init; } = 3;
}
