namespace GMForce.AI.Harness.Infrastructure.Processes;

/// <param name="Mark">
/// Carried by every process the command starts, so all of them can be stopped. Commands that run at the same time need different
/// marks, or the first one to end would stop the others. Empty for work outside a run.
/// </param>
public record AgentCommand(Guid Mark, string Folder, IReadOnlyList<string> Words)
{
    public string Input { get; init; } = "";

    /// <summary>Null means the agent's own account, which may change the files it works on.</summary>
    public Account? Account { get; init; }

    /// <summary>Added to the few variables the agent may see.</summary>
    public IReadOnlyDictionary<string, string> Variables { get; init; } = new Dictionary<string, string>();

    /// <summary>Null means the configured limit for commands.</summary>
    public TimeSpan? Timeout { get; init; }
}
