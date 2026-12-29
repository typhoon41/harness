namespace GMForce.AI.Harness.Agents.Settings;

/// <summary>The content of <c>agents.json</c>: which agents exist, what they all have to know, and who may do which stage.</summary>
public class ProcessSettings
{
    public IReadOnlyList<string> Marketplaces { get; init; } = [];

    /// <summary>Every agent gets these, in every stage.</summary>
    public IReadOnlyList<string> Plugins { get; init; } = [];

    public IReadOnlyDictionary<string, AgentSettings> Agents { get; init; } = new Dictionary<string, AgentSettings>();
    public IReadOnlyDictionary<string, StageSettings> Stages { get; init; } = new Dictionary<string, StageSettings>();
}
