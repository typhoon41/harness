using System.ComponentModel;

namespace GMForce.AI.Harness.Domain.Models;

public record PickupReport(
    [property: Description("The reference of the ticket to take, exactly as listed. Empty when every ticket has to wait.")] string Ticket,
    [property: Description("Why this ticket, or why none, in one sentence.")] string Reason,
    [property: Description("Every ticket that has to wait although it is more urgent. All of them when none is taken.")] IReadOnlyList<SkippedTicket> Skipped);
