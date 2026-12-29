namespace GMForce.AI.Harness.Domain.Models;

/// <param name="Reference">How commits and pull requests mention the ticket, such as <c>AB#50</c>.</param>
public record TicketIdentity(string Id, string Reference, string Title, Uri Url)
{
    /// <summary>The name of the tracker. Runs stored before there was a choice name none. They are all from Azure Boards.</summary>
    public string Tracker { get; init; } = "AzureBoards";
}
