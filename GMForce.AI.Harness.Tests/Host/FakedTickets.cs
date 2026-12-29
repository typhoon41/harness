using System.Collections.Concurrent;
using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.Tests.Host;

internal static class FakedTickets
{
    /// <summary>
    /// Returns the board's unflagged tickets too, so the tests prove that the harness checks the flag itself. Priorities are numbers,
    /// and 1 is the most urgent.
    /// </summary>
    public static ITicketSource On(ConcurrentDictionary<string, Ticket> board)
    {
        var result = A.Fake<ITicketSource>();
        _ = A.CallTo(() => result.Flagged(A<CancellationToken>._)).ReturnsLazily(IReadOnlyList<Ticket> () =>
            [.. board.Values.OrderBy(ticket => ticket.Priority, StringComparer.Ordinal).ThenBy(ticket => ticket.Identity.Id, StringComparer.Ordinal)]);
        _ = A.CallTo(() => result.Find(A<string>._, A<CancellationToken>._))
            .ReturnsLazily((string ticketId, CancellationToken _) => board.GetValueOrDefault(ticketId));
        _ = A.CallTo(() => result.RemoveFlag(A<string>._, A<CancellationToken>._))
            .Invokes((string ticketId, CancellationToken _) => board[ticketId] = board[ticketId] with { IsFlagged = false });
        result.Answer();
        return result;
    }

    public static void BreakFlagRemovalOnce(this ITicketSource tickets) =>
        _ = A.CallTo(() => tickets.RemoveFlag(A<string>._, A<CancellationToken>._))
            .ThrowsAsync(new HttpRequestException("The board is unreachable.")).Once();

    /// <summary>Somebody answers the question on the ticket.</summary>
    public static void Answer(this ITicketSource tickets, params IReadOnlyList<Remark> remarks) =>
        _ = A.CallTo(() => tickets.RemarksAfter(A<string>._, A<string>._, A<CancellationToken>._))
            .ReturnsLazily((string _, string key, CancellationToken _) => tickets.HasComment(key) ? remarks : []);
}
