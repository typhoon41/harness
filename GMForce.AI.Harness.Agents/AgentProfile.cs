using GMForce.AI.Harness.Agents.Settings;

namespace GMForce.AI.Harness.Agents;

/// <summary>An agent of the settings, ready for one stage.</summary>
public record AgentProfile(string Name, string Provider, string Model, string Effort, IReadOnlyList<string> Tools)
{
    private static readonly string[] WritingTools = ["Edit", "Write"];

    public TokenPrice Price { get; init; } = new();

    /// <summary>False in a stage whose agents only look at the work of others.</summary>
    public bool ChangesFiles => Tools.Any(tool => WritingTools.Contains(tool.Split('(')[0]));
}
