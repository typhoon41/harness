namespace GMForce.AI.Harness.Domain.Models;

/// <param name="Reference">How commits and pull requests mention the ticket, such as <c>AB#50</c>.</param>
public record TicketIdentity(string Id, string Reference, string Title, Uri Url);
