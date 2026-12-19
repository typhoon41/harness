using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.Tests.Host;

/// <summary>A board in memory. Like the real one it keeps one comment per key.</summary>
public class PlayedTicketSource : ITicketSource
{
    private readonly Dictionary<string, Ticket> _tickets = [];

    public Dictionary<string, string> Comments { get; } = [];

    public bool IsBrokenForFlags { get; set; }

    public void Put(Ticket ticket) => _tickets[ticket.Identity.Id] = ticket;

    public bool IsFlagged(string ticketId) => _tickets[ticketId].IsFlagged;

    /// <summary>Returns unflagged tickets too, so the tests prove that the harness checks the flag itself.</summary>
    public Task<IReadOnlyList<Ticket>> Flagged(CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<Ticket>>([.. _tickets.Values]);

    public Task<Ticket?> Find(string ticketId, CancellationToken cancellationToken) => Task.FromResult(_tickets.GetValueOrDefault(ticketId));

    public Task Comment(string ticketId, string key, string markdown, CancellationToken cancellationToken)
    {
        Comments[$"{ticketId} {key}"] = markdown;
        return Task.CompletedTask;
    }

    public Task RemoveFlag(string ticketId, CancellationToken cancellationToken)
    {
        if (IsBrokenForFlags)
        {
            throw new HttpRequestException("The board is unreachable.");
        }
        Put(_tickets[ticketId] with { IsFlagged = false });
        return Task.CompletedTask;
    }
}
