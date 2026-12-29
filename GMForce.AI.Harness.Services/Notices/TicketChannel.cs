using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.Services.Notices;

public class TicketChannel(ITicketSource tickets) : INoticeChannel
{
    public const string ChannelName = "Ticket";

    public string Name => ChannelName;

    public async Task Deliver(Notice notice, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(notice);
        await tickets.Comment(notice.TicketId, notice.Key, notice.Text, cancellationToken);
        if (notice.RemovesFlag)
        {
            await tickets.RemoveFlag(notice.TicketId, cancellationToken);
        }
    }
}
