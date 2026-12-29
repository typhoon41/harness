using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Models;
using GMForce.NDDD.Contracts;

namespace GMForce.AI.Harness.Services.Notices;

/// <summary>Hands owed notices to their channels, oldest first.</summary>
public class NoticeDelivery(
    IEnumerable<INoticeChannel> channels,
    INoticeRetrievalRepository notices,
    INoticeModificationRepository changes,
    IUnitOfWork unitOfWork)
{
    public async Task DeliverAll(CancellationToken cancellationToken)
    {
        foreach (var notice in await notices.Owed(cancellationToken))
        {
            await Deliver(notice, cancellationToken);
        }
    }

    private async Task Deliver(Notice notice, CancellationToken cancellationToken)
    {
        await channels.Single(channel => channel.Name == notice.Channel).Deliver(notice, cancellationToken);
        await changes.Remove(notice, cancellationToken);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
