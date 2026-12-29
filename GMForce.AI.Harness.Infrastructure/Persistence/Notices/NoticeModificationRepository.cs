using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace GMForce.AI.Harness.Infrastructure.Persistence.Notices;

public class NoticeModificationRepository(HarnessContext context) : INoticeModificationRepository
{
    private DbSet<NoticeDto> Notices => context.Set<NoticeDto>();

    public void Add(Notice notice) => Notices.Add(NoticeDto.MapFrom(notice));

    public async Task Remove(Notice notice, CancellationToken cancellationToken) =>
        Notices.RemoveRange(await Notices.Where(stored => stored.Id == notice.Id).ToListAsync(cancellationToken));

    public async Task RemoveAllOf(Guid runId, CancellationToken cancellationToken) =>
        Notices.RemoveRange(await Notices.Where(stored => stored.RunId == runId).ToListAsync(cancellationToken));
}
