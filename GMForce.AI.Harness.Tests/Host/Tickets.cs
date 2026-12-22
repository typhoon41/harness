using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.Tests.Host;

internal static class Tickets
{
    public static Ticket Flagged => Numbered(7);

    public static Ticket Unflagged => Flagged with { IsFlagged = false };

    public static Ticket Edited => Flagged with { Sections = [new TicketSection("Description", "A red button instead.")] };

    public static Ticket Numbered(int id) => new(
        new TicketIdentity($"{id}", $"AB#{id}", "Add a button", new Uri($"https://boards.example/{id}")),
        true,
        [new TicketSection("Description", "A blue button.")]);
}
