using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.Domain.Contracts;

public interface IUsagePauseRetrievalRepository
{
    Task<UsagePause> Current(CancellationToken cancellationToken);
}
