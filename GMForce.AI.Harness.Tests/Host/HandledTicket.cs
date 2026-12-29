using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.Tests.Host;

/// <summary>Everything a person can see after the harness has dealt with the ticket.</summary>
internal sealed record HandledTicket(string Status, bool IsFlagged, int Comments, int Implementations, int Pushes, int PullRequests)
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
            runs is [var latest, ..] ? StatusOf(latest) : "None",
            harness.Board[ticketId].IsFlagged,
            harness.Tickets.Comments().Length,
            harness.Agent.Implementations().Length,
            harness.Workspace.CallsTo(nameof(IWorkspace.Push)).Length,
            harness.PullRequests.CallsTo(nameof(IPullRequestPublisher.Open)).Length);
    }

    public static string StatusOf(TicketRun run) => run.State.Condition.Describe(run.State.Stage);
}
