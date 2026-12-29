using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.Domain.Contracts;

public interface INoticeRetrievalRepository
{
    /// <summary>The notices nobody has delivered yet, oldest first.</summary>
    Task<IReadOnlyList<Notice>> Owed(CancellationToken cancellationToken);

    Task<bool> IsOwedBy(Guid runId, CancellationToken cancellationToken);
}
