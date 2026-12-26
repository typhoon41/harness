using GMForce.AI.Harness.Domain.Enumerations;

namespace GMForce.AI.Harness.Domain.Models;

/// <param name="Reference">How commits and pull requests mention the ticket, such as <c>AB#50</c>.</param>
public record TicketIdentity(string Id, string Reference, string Title, Uri Url)
{
    /// <summary>Runs stored before there was a choice name no tracker. They are all from Azure Boards.</summary>
    public Tracker Tracker { get; init; } = Tracker.AzureBoards;
}
