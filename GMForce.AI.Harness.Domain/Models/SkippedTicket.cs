using System.ComponentModel;

namespace GMForce.AI.Harness.Domain.Models;

public record SkippedTicket(
    [property: Description("The reference of the ticket, exactly as listed.")] string Ticket,
    [property: Description("What it conflicts with, in one sentence.")] string Reason);
