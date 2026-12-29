using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.Domain.Contracts;

/// <summary>Where tickets come from. A new source implements this and registers itself in its own Autofac module.</summary>
public interface ITicketSource
{
    /// <summary>
    /// Open tickets that carry the flag: the most urgent first, and the oldest first among those that are equally urgent. A ticket
    /// without the flag must never be returned.
    /// </summary>
    Task<IReadOnlyList<Ticket>> Flagged(CancellationToken cancellationToken);

    Task<Ticket?> Find(string ticketId, CancellationToken cancellationToken);

    /// <param name="key">Identifies the comment, so repeating the call after a crash does not post it twice.</param>
    /// <param name="markdown">The comment's text.</param>
    Task Comment(string ticketId, string key, string markdown, CancellationToken cancellationToken);

    /// <summary>What people wrote after the comment with this key, oldest first. Empty while there is no such comment.</summary>
    Task<IReadOnlyList<Remark>> RemarksAfter(string ticketId, string key, CancellationToken cancellationToken);

    Task RemoveFlag(string ticketId, CancellationToken cancellationToken);
}
