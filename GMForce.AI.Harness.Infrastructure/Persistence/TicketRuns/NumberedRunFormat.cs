using System.Text.Json.Nodes;

namespace GMForce.AI.Harness.Infrastructure.Persistence.TicketRuns;

/// <summary>The first versions stored a run's status and tracker as numbers. Only this class still knows what they meant.</summary>
internal static class NumberedRunFormat
{
    private const string Status = "Status";
    private const string Ticket = "Ticket";
    private const string Tracker = "Tracker";

    private static readonly string[] Trackers = ["AzureBoards", "Jira"];

    // The stage of a finished run matters only when it is retried, which continues it where its checked change was published.
    private static readonly (string Stage, string Condition)[] Statuses =
    [
        ("Estimation", "Queued"), ("Estimation", "InProgress"), ("Coding", "InProgress"), ("Publishing", "InProgress"),
        ("Publishing", "SentBack"), ("Publishing", "Failed"), ("Publishing", "Completed"), ("Publishing", "Cancelled")
    ];

    public static void Upgrade(JsonObject state)
    {
        if (state[Status] is not { } status)
        {
            return;
        }

        var (stage, condition) = Statuses[status.GetValue<int>() - 1];
        _ = state.Remove(Status);
        state["Stage"] = stage;
        state["Condition"] = new JsonObject { ["Kind"] = condition };
        if (state[Ticket] is JsonObject ticket && ticket[Tracker] is { } tracker)
        {
            ticket[Tracker] = Trackers[tracker.GetValue<int>() - 1];
        }
    }
}
