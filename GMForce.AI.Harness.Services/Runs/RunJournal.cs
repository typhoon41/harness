using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Models;
using GMForce.NDDD.Contracts;

namespace GMForce.AI.Harness.Services.Runs;

/// <summary>Commits a run after every step, because work outside a web request has no transaction filter.</summary>
public class RunJournal(ITicketRunModificationRepository runs, IUnitOfWork unitOfWork)
{
    public async Task Save(TicketRun run, CancellationToken cancellationToken)
    {
        await runs.Update(run, cancellationToken);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
