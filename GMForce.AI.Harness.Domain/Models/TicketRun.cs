using GMForce.AI.Harness.Domain.Enumerations;
using GMForce.AI.Harness.Domain.Exceptions;
using GMForce.NDDD.Concepts;

namespace GMForce.AI.Harness.Domain.Models;

/// <summary>One attempt at one ticket, from the readiness check to the pull request.</summary>
public class TicketRun(Guid id, TicketRunState state) : Entity<Guid>(id)
{
    public TicketRunState State { get; private set; } = state;

    public bool IsFinished => State.Status.IsFinished;

    public decimal Cost => State.EarlierCost + State.SessionCost;

    public static TicketRun For(TicketIdentity ticket, string branch, DateTimeOffset now) =>
        new(Guid.CreateVersion7(now), new TicketRunState(ticket, branch, RunStatus.Queued, now));

    /// <summary>A ticket that came back flagged again gets a new run, but only once its old notice has removed the flag.</summary>
    public bool AllowsNewRun() =>
        (State.Status == RunStatus.SentBack || State.Status == RunStatus.Cancelled) && State.Notice is null or { IsDelivered: true };

    public void Check(DateTimeOffset now) => Change(State with
    {
        Status = RunStatus.Checking,
        StartedAt = State.StartedAt ?? now,
        Fingerprint = null,
        SessionId = null,
        RepairRounds = 0,
        Problems = null,
        EarlierCost = Cost,
        SessionCost = 0
    });

    public void Accept(string fingerprint) => Change(State with
    {
        Status = RunStatus.Implementing,
        Fingerprint = fingerprint,
        EarlierCost = Cost,
        SessionCost = 0
    });

    public void Work(Guid sessionId) => Change(State with { SessionId = sessionId });

    public void Spend(decimal sessionCost) => Change(State with { SessionCost = sessionCost });

    public bool TryRepair(string problems, int maximumRounds)
    {
        if (State.RepairRounds >= maximumRounds)
        {
            return false;
        }

        Change(State with { RepairRounds = State.RepairRounds + 1, Problems = problems });
        return true;
    }

    public void Publish(PullRequestDraft pullRequest, string checkedCommit) => Change(State with
    {
        Status = RunStatus.Publishing,
        PullRequest = pullRequest,
        CheckedCommit = checkedCommit
    });

    public void SendBack(string summary, IReadOnlyList<MissingDetail> missing, Notice notice, DateTimeOffset now) =>
        Finish(State with { Status = RunStatus.SentBack, Reason = summary, Missing = missing, Notice = notice }, now);

    public void Complete(Uri pullRequestUrl, Notice notice, DateTimeOffset now) =>
        Finish(State with { Status = RunStatus.Completed, PullRequestUrl = pullRequestUrl, Notice = notice }, now);

    public void Fail(string reason, Notice notice, DateTimeOffset now) =>
        Finish(State with { Status = RunStatus.Failed, Reason = reason, Notice = notice }, now);

    public void Cancel(string reason, Notice? notice, DateTimeOffset now) =>
        Finish(State with { Status = RunStatus.Cancelled, Reason = reason, Notice = notice }, now);

    /// <summary>Work that already passed every check is only published again; anything else starts over.</summary>
    public void Retry()
    {
        if (State.Status != RunStatus.Failed)
        {
            throw new RunNotFailedException();
        }

        State = State with
        {
            Status = State.CheckedCommit is null ? RunStatus.Queued : RunStatus.Publishing,
            Reason = null,
            FinishedAt = null,
            Notice = null
        };
    }

    public void Deliver()
    {
        if (State.Notice is { } notice)
        {
            State = State with { Notice = notice with { IsDelivered = true } };
        }
    }

    private void Finish(TicketRunState next, DateTimeOffset now) => Change(next with { FinishedAt = now });

    private void Change(TicketRunState next)
    {
        if (IsFinished)
        {
            throw new RunFinishedException();
        }

        State = next;
    }
}
