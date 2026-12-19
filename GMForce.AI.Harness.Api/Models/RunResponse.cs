using GMForce.AI.Harness.Domain.Enumerations;
using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.Api.Models;

public record RunResponse(
    Guid Id,
    string Reference,
    string Title,
    Uri TicketUrl,
    string Status,
    bool IsFinished,
    bool CanRetry,
    DateTimeOffset CreatedAt,
    DateTimeOffset? FinishedAt,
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
            run.State.Status.DisplayName, run.IsFinished, run.State.Status == RunStatus.Failed,
            run.State.CreatedAt, run.State.FinishedAt, run.State.RepairRounds, run.Cost,
            observed.Activity, run.State.Reason, run.State.Missing, run.State.PullRequestUrl);
    }
}
