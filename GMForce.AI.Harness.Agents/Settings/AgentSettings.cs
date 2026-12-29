namespace GMForce.AI.Harness.Agents.Settings;

public class AgentSettings
{
    /// <summary>The name an <see cref="IAgentClient"/> registers.</summary>
    public string Provider { get; init; } = "";

    public string Model { get; init; } = "";
    public string Effort { get; init; } = "";

    /// <summary>Read by the agent that chooses, so it decides which tickets this one gets.</summary>
    public string GoodFor { get; init; } = "";

    public TokenPrice Price { get; init; } = new();
}
