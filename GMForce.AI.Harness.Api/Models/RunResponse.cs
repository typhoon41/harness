using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.Api.Models;

public record RunResponse(
    Guid Id,
    string Reference,
    string Title,
    Uri TicketUrl,
    string Status,
    bool IsFinished,
    bool IsWaitingForHuman,
    bool CanRetry,
    DateTimeOffset CreatedAt,
    DateTimeOffset? FinishedAt,
    int Round,
    int RepairRounds,
    decimal Cost,
    string? Activity,
    string? Reason,
    IReadOnlyList<MissingDetail> Missing,
    Uri? PullRequestUrl)
{
    public static RunResponse From(ObservedRun observed)
    {
        ArgumentNullException.ThrowIfNull(observed);
        var run = observed.Run;
        return new RunResponse(run.Id, run.State.Ticket.Reference, run.State.Ticket.Title, run.State.Ticket.Url,
            run.State.Condition.Describe(run.CurrentWork), run.IsFinished, run.State.Condition.IsWaitingForHuman, run.State.Condition.CanRetry,
            run.State.CreatedAt, run.State.FinishedAt, run.State.Round, run.State.RepairRounds, run.Cost,
            observed.Activity, run.State.Reason ?? run.State.Question?.Reason, run.State.Missing, run.State.PullRequestUrl);
    }
}
