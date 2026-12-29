using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.Tests.Host;

/// <summary>Everything a person can see after the harness has dealt with the ticket.</summary>
internal sealed record HandledTicket(string Status, bool IsFlagged, int Comments, int Implementations, int Pushes, int PullRequests)
{
    public int Reviews { get; init; }

    /// <summary>Each of them sends mails, unlike a changed description.</summary>
    public int PullRequestComments { get; init; }

    /// <summary>How often the harness itself has asked for a merge.</summary>
    public int Merges { get; init; }

    public int Tests { get; init; }

    public static HandledTicket Published => new("Completed", true, 1, 1, 1, 1) { Reviews = 1, PullRequestComments = 1 };

    /// <summary>Merged by the harness. Only the ticket gets a comment, because the page tells everybody about the merge by itself.</summary>
    public static HandledTicket Merged => Published with { PullRequestComments = 0, Merges = 1 };

    /// <summary>The published change waits for a person, who was told on the pull request and on the ticket.</summary>
    public static HandledTicket Asked => Published with { Status = "Waiting for you" };

    /// <summary>There is no pull request yet, so the question is on the ticket.</summary>
    public static HandledTicket AskedOnTicket => new("Waiting for you", true, 1, 1, 0, 0);

    /// <summary>Sent back by the estimation, before any work.</summary>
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
            harness.PullRequests.CallsTo(nameof(IPullRequests.Open)).Select(call => call.Arguments[0]).Distinct().Count())
        {
            Reviews = harness.Agent.Reviews().Length,
            PullRequestComments = harness.PullRequests.Comments().Length,
            Merges = harness.PullRequests.CallsTo(nameof(IPullRequests.Merge)).Length,
            Tests = harness.Agent.Tests().Length
        };
    }

    public static string StatusOf(TicketRun run) => run.State.Condition.Describe(run.State.Stage);
}
