using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace GMForce.AI.Harness.Infrastructure.Persistence.UsagePauses;

public class UsagePauseRetrievalRepository(HarnessContext context) : IUsagePauseRetrievalRepository
{
    public async Task<UsagePause> Current(CancellationToken cancellationToken) =>
        (await context.Set<UsagePauseDto>().AsNoTracking().SingleOrDefaultAsync(cancellationToken))?.MapToUsagePause() ?? UsagePause.None;
}
