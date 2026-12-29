namespace GMForce.AI.Harness.Agents;

/// <summary>What the agent of each run is doing right now, for the status page only.</summary>
public interface IAgentActivity
{
    void Report(Guid runId, string activity);

    string? Latest(Guid runId);

    void Forget(Guid runId);
}
