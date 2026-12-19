using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.Domain.Contracts;

public interface ITicketRunModificationRepository
{
    void Add(TicketRun run);

    Task Update(TicketRun run, CancellationToken cancellationToken);
}
