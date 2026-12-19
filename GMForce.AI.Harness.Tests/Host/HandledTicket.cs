namespace GMForce.AI.Harness.Tests.Host;

/// <summary>Everything a person can see after the harness has dealt with the ticket.</summary>
public record HandledTicket(string Status, bool IsFlagged, int Comments, int Implementations, int Pushes, int PullRequests)
{
    public static HandledTicket Published => new("Completed", true, 1, 1, 1, 1);

    /// <summary>Sent back by the readiness check, before any work.</summary>
    public static HandledTicket SentBack => new("Sent back", false, 1, 0, 0, 0);

    public static HandledTicket Failed => new("Failed", true, 1, 0, 0, 0);

    public static HandledTicket Cancelled => new("Cancelled", false, 0, 0, 0, 0);

    public static async Task<HandledTicket> Read(RehearsedHarness harness, string ticketId = "7")
    {
        var runs = await harness.Runs();
        return new HandledTicket(
            runs is [var latest, ..] ? latest.State.Status.DisplayName : "None",
            harness.Tickets.IsFlagged(ticketId),
            harness.Tickets.Comments.Count,
            harness.Claude.Implementations.Count,
            harness.Workspace.Pushed.Count,
            harness.PullRequests.Opened.Count);
    }
}
