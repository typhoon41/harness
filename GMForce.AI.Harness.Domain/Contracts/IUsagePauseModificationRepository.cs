using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.Domain.Contracts;

public interface IUsagePauseModificationRepository
{
    Task Replace(UsagePause pause, CancellationToken cancellationToken);
}
