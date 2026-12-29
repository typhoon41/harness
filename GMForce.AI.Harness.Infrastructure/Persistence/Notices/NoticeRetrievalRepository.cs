using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace GMForce.AI.Harness.Infrastructure.Persistence.Notices;

public class NoticeRetrievalRepository(HarnessContext context, ActiveTracker tracker) : INoticeRetrievalRepository
{
    public async Task<IReadOnlyList<Notice>> Owed(CancellationToken cancellationToken)
    {
        var notices = await context.Set<NoticeDto>().AsNoTracking()
            .Where(notice => notice.Tracker == tracker.Name).OrderBy(notice => notice.Id).ToListAsync(cancellationToken);
        return [.. notices.Select(notice => notice.MapToNotice())];
    }

    public Task<bool> IsOwedBy(Guid runId, CancellationToken cancellationToken) =>
        context.Set<NoticeDto>().AnyAsync(notice => notice.RunId == runId, cancellationToken);
}
