namespace GMForce.AI.Harness.Agents;

public interface IAgentClient
{
    /// <summary>What the settings call the provider.</summary>
    string Provider { get; }

    Task<AgentOutcome> Run(AgentRequest request, CancellationToken cancellationToken);
}
