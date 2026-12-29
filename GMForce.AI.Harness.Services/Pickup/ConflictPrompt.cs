using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.Services.Pickup;

/// <summary>
/// Shows an agent the tickets that could be taken beside the work in progress. It contains nothing that changes by itself, so the
/// same text means that nothing has changed.
/// </summary>
public class ConflictPrompt(ITicketSource tickets, ITemplateLibrary templates)
{
    // The start of a ticket says what it is about, and its details are read by the estimation.
    private const int LongestTicket = 3_000;

    public async Task<string> For(IReadOnlyList<Ticket> candidates, IReadOnlyList<TicketRun> running, CancellationToken cancellationToken)
    {
        List<string> work = [];
        foreach (var run in running)
        {
            work.Add(Describe(run, await tickets.Find(run.State.Ticket.Id, cancellationToken)));
        }

        return templates.Render("pickup", new Dictionary<string, string>
        {
            ["tickets"] = string.Join("\n\n", candidates.Select(Describe)),
            ["work"] = string.Join("\n\n", work)
        });
    }

    private static string Describe(Ticket ticket) =>
        $"[{ticket.Identity.Reference}], priority: {(ticket.Priority.Length > 0 ? ticket.Priority : "none")}\n{Start(ticket.Text())}";

    private static string Describe(TicketRun run, Ticket? ticket) =>
        $"[{run.State.Ticket.Reference}], will most likely touch: {string.Join(", ", run.State.LikelyPaths)}\n{Start(ticket?.Text() ?? run.State.Ticket.Title)}";

    private static string Start(string text) => (text.Length <= LongestTicket ? text : $"{text[..LongestTicket]}...").Trim();
}
