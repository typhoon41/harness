namespace GMForce.AI.Harness.Agents;

/// <summary>Hands a request to the client of the provider its agent belongs to.</summary>
public class AgentClients(IEnumerable<IAgentClient> clients)
{
    public async Task<AgentOutcome> Run(AgentRequest request, CancellationToken cancellationToken)
    {
        try
        {
            return await clients.Single(client => client.Provider == request.Profile.Provider).Run(request, cancellationToken);
        }
        catch (TimeoutException exception)
        {
            return new AgentFailure(exception.Message);
        }
    }
}
