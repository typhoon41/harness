using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.Domain.Contracts;

public interface ITicketRunRetrievalRepository
{
    Task<TicketRun?> Find(Guid runId, CancellationToken cancellationToken);

    Task<TicketRun?> Latest(string ticketId, CancellationToken cancellationToken);

    Task<IReadOnlyList<TicketRun>> Unfinished(CancellationToken cancellationToken);

    Task<IReadOnlyList<TicketRun>> OwingNotice(CancellationToken cancellationToken);

    Task<IReadOnlyList<TicketRun>> Recent(int count, CancellationToken cancellationToken);
}
