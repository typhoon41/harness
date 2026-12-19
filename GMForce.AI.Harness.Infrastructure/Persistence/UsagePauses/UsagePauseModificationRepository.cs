using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace GMForce.AI.Harness.Infrastructure.Persistence.UsagePauses;

public class UsagePauseModificationRepository(HarnessContext context) : IUsagePauseModificationRepository
{
    public async Task Replace(UsagePause pause, CancellationToken cancellationToken)
    {
        var pauses = context.Set<UsagePauseDto>();
        if (await pauses.SingleOrDefaultAsync(cancellationToken) is { } stored)
        {
            // Another run may have changed the row since this context first read it.
            await context.Entry(stored).ReloadAsync(cancellationToken);
            stored.Update(pause);
            return;
        }
        _ = pauses.Add(UsagePauseDto.MapFrom(pause));
    }
}
