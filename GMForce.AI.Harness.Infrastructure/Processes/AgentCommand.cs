namespace GMForce.AI.Harness.Infrastructure.Processes;

/// <param name="RunId">Marks every process the command starts, so all of them can be stopped. Empty for work outside a run.</param>
public record AgentCommand(Guid RunId, string Folder, IReadOnlyList<string> Words)
{
    public string Input { get; init; } = "";

    /// <summary>Added to the few variables the agent may see.</summary>
    public IReadOnlyDictionary<string, string> Variables { get; init; } = new Dictionary<string, string>();

    /// <summary>Null means the configured limit for commands.</summary>
    public TimeSpan? Timeout { get; init; }
}
