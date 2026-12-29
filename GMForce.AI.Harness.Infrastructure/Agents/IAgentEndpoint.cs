using Microsoft.AspNetCore.Routing;

namespace GMForce.AI.Harness.Infrastructure.Agents;

/// <summary>Addresses of the harness that the program of a provider calls while it works.</summary>
public interface IAgentEndpoint
{
    void Map(IEndpointRouteBuilder routes);
}
