using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace GMForce.AI.Harness.Infrastructure.Persistence.TicketRuns;

public class TicketRunModificationRepository(HarnessContext context) : ITicketRunModificationRepository
{
    public void Add(TicketRun run) => context.Set<TicketRunDto>().Add(TicketRunDto.MapFrom(run));

    public async Task Update(TicketRun run, CancellationToken cancellationToken)
    {
        var stored = await context.Set<TicketRunDto>().SingleAsync(candidate => candidate.Id == run.Id, cancellationToken);
        stored.Update(run);
    }
}
