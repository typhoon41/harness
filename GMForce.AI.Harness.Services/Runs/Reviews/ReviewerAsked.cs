using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.Services.Runs.Reviews;

public class ReviewerAsked : IEscalationRule
{
    public IEnumerable<string> ReasonsFor(TicketRun run) => run.State.Reviews.Latest() is { } latest
        ? latest.Reviews.Where(review => review.Report.NeedsHuman())
            .Select(review => $"**{review.Agent}**, who reviewed the change: {review.Report.HumanReason}")
        : [];
}
