using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Services.Decisions;

namespace GMForce.AI.Harness.Services.Pickup;

/// <param name="Decision">Who chose it, and why.</param>
/// <param name="Cost">What the choice has cost.</param>
public record PickedTicket(Ticket Ticket, Decision Decision, decimal Cost)
{
    public const string Choice = "take the ticket";

    /// <summary>Takes the first of the tickets without asking an agent.</summary>
    /// <param name="tickets">The most urgent one first.</param>
    public static PickedTicket MostUrgent(IReadOnlyList<Ticket> tickets, string reason) => Of(tickets, tickets[0], Decision.Harness, reason, 0);

    /// <param name="tickets">Every ticket that could have been taken.</param>
    public static PickedTicket Of(IReadOnlyList<Ticket> tickets, Ticket picked, string decider, string reason, decimal cost) =>
        new(picked, new Decision(decider, Choice, reason)
        {
            Rejected = [.. tickets.Where(ticket => ticket != picked).Select(ticket => ticket.Identity.Reference)]
        }, cost);
}
