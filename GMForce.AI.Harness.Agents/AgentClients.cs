namespace GMForce.AI.Harness.Agents;

/// <summary>Hands a request to the client of the provider its agent belongs to.</summary>
public class AgentClients(IEnumerable<IAgentClient> clients)
{
    public Task<AgentOutcome> Run(AgentRequest request, CancellationToken cancellationToken) =>
        clients.Single(client => client.Provider == request.Profile.Provider).Run(request, cancellationToken);
}
