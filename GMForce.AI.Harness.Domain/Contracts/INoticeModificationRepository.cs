using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.Domain.Contracts;

public interface INoticeModificationRepository
{
    void Add(Notice notice);

    /// <summary>Forgets a delivered notice.</summary>
    Task Remove(Notice notice, CancellationToken cancellationToken);

    /// <summary>Forgets what a run still owes, because it goes on.</summary>
    Task RemoveAllOf(Guid runId, CancellationToken cancellationToken);
}
