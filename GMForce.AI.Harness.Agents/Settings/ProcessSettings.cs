namespace GMForce.AI.Harness.Agents.Settings;

/// <summary>The content of <c>agents.json</c>: which agents and people exist, what every agent has to know, and who may do which stage.</summary>
public class ProcessSettings
{
    public IReadOnlyList<string> Marketplaces { get; init; } = [];

    /// <summary>Every agent gets these, in every stage.</summary>
    public IReadOnlyList<string> Plugins { get; init; } = [];

    public IReadOnlyDictionary<string, AgentSettings> Agents { get; init; } = new Dictionary<string, AgentSettings>();
    public IReadOnlyDictionary<string, HumanSettings> Humans { get; init; } = new Dictionary<string, HumanSettings>();
    public IReadOnlyDictionary<string, StageSettings> Stages { get; init; } = new Dictionary<string, StageSettings>();

    /// <summary>False when the settings do not have the stage or have switched it off.</summary>
    public bool Includes(string stage) => Stages.TryGetValue(stage, out var settings) && settings.Enabled;

    /// <summary>False when no stage names an agent of the provider, whoever else is listed.</summary>
    public bool Uses(string provider) => Agents
        .Where(agent => agent.Value.Provider == provider)
        .Any(agent => Stages.Values.Any(stage => stage.Enabled && stage.Agents.Contains(agent.Key)));
}
