namespace GMForce.AI.Harness.Agents;

public interface IAgentClient
{
    Task<AgentOutcome> Run(AgentRequest request, CancellationToken cancellationToken);
}
