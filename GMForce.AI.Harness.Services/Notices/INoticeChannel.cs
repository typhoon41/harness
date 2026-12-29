using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.Services.Notices;

/// <summary>Brings a notice to the page it is meant for. A crash can repeat a delivery, so doing it twice must change nothing.</summary>
public interface INoticeChannel
{
    /// <summary>What the stored notices call the channel, so it never changes.</summary>
    string Name { get; }

    Task Deliver(Notice notice, CancellationToken cancellationToken);
}
