using GMForce.AI.Harness.Domain.Claude;

namespace GMForce.AI.Harness.Domain.Contracts;

public interface IClaudeClient
{
    Task<ClaudeOutcome> Run(ClaudeRequest request, CancellationToken cancellationToken);
}
