using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Models;
using GMForce.NDDD.Contracts;

namespace GMForce.AI.Harness.Services.Scheduling;

/// <summary>Posts owed comments. A crash in between repeats the delivery, which the ticket source recognises by its key.</summary>
public class NoticeDelivery(
    ITicketSource tickets,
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
        await tickets.Comment(notice.TicketId, notice.Key, notice.Text, cancellationToken);
        if (notice.RemovesFlag)
        {
            await tickets.RemoveFlag(notice.TicketId, cancellationToken);
        }

        await changes.Remove(notice, cancellationToken);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
