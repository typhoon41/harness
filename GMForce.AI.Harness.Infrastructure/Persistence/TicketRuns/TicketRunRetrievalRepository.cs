using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace GMForce.AI.Harness.Infrastructure.Persistence.TicketRuns;

public class TicketRunRetrievalRepository(HarnessContext context) : ITicketRunRetrievalRepository
{
    private IQueryable<TicketRunDto> Runs => context.Set<TicketRunDto>().AsNoTracking();

    public async Task<TicketRun?> Find(Guid runId, CancellationToken cancellationToken) =>
        (await Runs.SingleOrDefaultAsync(run => run.Id == runId, cancellationToken))?.MapToTicketRun();

    public async Task<TicketRun?> Latest(string ticketId, CancellationToken cancellationToken) =>
        (await Runs.Where(run => run.TicketId == ticketId).OrderByDescending(run => run.CreatedAt).FirstOrDefaultAsync(cancellationToken))
            ?.MapToTicketRun();

    public Task<IReadOnlyList<TicketRun>> Unfinished(CancellationToken cancellationToken) =>
        Read(Runs.Where(run => !run.IsFinished).OrderBy(run => run.CreatedAt), cancellationToken);

    public Task<IReadOnlyList<TicketRun>> OwingNotice(CancellationToken cancellationToken) =>
        Read(Runs.Where(run => run.OwesNotice).OrderBy(run => run.CreatedAt), cancellationToken);

    public Task<IReadOnlyList<TicketRun>> Recent(int count, CancellationToken cancellationToken) =>
        Read(Runs.OrderByDescending(run => run.CreatedAt).Take(count), cancellationToken);

    private static async Task<IReadOnlyList<TicketRun>> Read(IQueryable<TicketRunDto> runs, CancellationToken cancellationToken) =>
        [.. (await runs.ToListAsync(cancellationToken)).Select(run => run.MapToTicketRun())];
}
