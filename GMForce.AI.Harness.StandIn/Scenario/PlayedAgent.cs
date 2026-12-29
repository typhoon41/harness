namespace GMForce.AI.Harness.StandIn.Scenario;

/// <summary>An agent of the stand-in's settings.</summary>
/// <param name="Model">Part of the name of its model.</param>
internal sealed record PlayedAgent(string Name, string Model)
{
    public static readonly PlayedAgent Estimator = new("estimator", "sonnet");

    /// <summary>Not the first one for the work in the settings, so the harness has to follow the choice.</summary>
    public static readonly PlayedAgent Quick = new("quick", "haiku");

    public static readonly PlayedAgent Thorough = new("thorough", "opus");

    /// <summary>Works with Codex, while all others work with Claude Code.</summary>
    public static readonly PlayedAgent Foreign = new("foreign", "astra");
}
