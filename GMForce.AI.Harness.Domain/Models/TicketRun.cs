using GMForce.AI.Harness.Domain.Conditions;
using GMForce.AI.Harness.Domain.Exceptions;
using GMForce.NDDD.Concepts;

namespace GMForce.AI.Harness.Domain.Models;

/// <summary>One attempt at one ticket, from the first stage to the last.</summary>
public class TicketRun(Guid id, TicketRunState state) : Entity<Guid>(id)
{
    private readonly List<Notice> _owed = [];

    public TicketRunState State { get; private set; } = state;

    public bool IsFinished => State.Condition.IsFinished;

    public decimal Cost => State.EarlierCost + State.SessionCost;

    public static TicketRun For(TicketIdentity ticket, string branch, string firstStage, DateTimeOffset now) =>
        new(Guid.CreateVersion7(now), new TicketRunState(ticket, branch, firstStage, new Queued(), now));

    public void Begin(DateTimeOffset now) => Change(State with { Condition = new InProgress(), StartedAt = State.StartedAt ?? now });

    public void Enter(string stage) => Change(State with { Stage = stage });

    /// <summary>Forgets what was found out about an earlier text of the ticket.</summary>
    public void StartOver() => Change(State with
    {
        Fingerprint = null,
        Complexity = null,
        LikelyPaths = [],
        Choices = [],
        SessionId = null,
        RepairRounds = 0,
        Problems = null,
        EarlierCost = Cost,
        SessionCost = 0
    });

    /// <param name="choices">Who really does the later stages, which can differ from what the estimate proposed.</param>
    public void Accept(string fingerprint, Estimate estimate, IReadOnlyList<AgentChoice> choices) => Change(State with
    {
        Fingerprint = fingerprint,
        Complexity = estimate.Complexity,
        LikelyPaths = estimate.LikelyPaths,
        Choices = choices,
        EarlierCost = Cost,
        SessionCost = 0
    });

    public void Work(Guid sessionId) => Change(State with { SessionId = sessionId });

    public void Spend(decimal sessionCost) => Change(State with { SessionCost = sessionCost });

    public bool CanRepair(int maximumRounds) => State.RepairRounds < maximumRounds;

    public void Repair(string problems) => Change(State with { RepairRounds = State.RepairRounds + 1, Problems = problems });

    public void Propose(PullRequestDraft pullRequest, string checkedCommit) =>
        Change(State with { PullRequest = pullRequest, CheckedCommit = checkedCommit });

    public void Publish(Uri pullRequestUrl) => Change(State with { PullRequestUrl = pullRequestUrl });

    public void SendBack(string summary, IReadOnlyList<MissingDetail> missing, DateTimeOffset now) =>
        Finish(State with { Condition = new SentBack(), Reason = summary, Missing = missing }, now);

    public void Complete(DateTimeOffset now) => Finish(State with { Condition = new Completed() }, now);

    public void Fail(string reason, DateTimeOffset now) => Finish(State with { Condition = new Failed(), Reason = reason }, now);

    public void Cancel(string reason, DateTimeOffset now) => Finish(State with { Condition = new Cancelled(), Reason = reason }, now);

    /// <summary>Work that already passed every check continues where it failed; anything else starts over.</summary>
    public void Retry(string firstStage)
    {
        if (!State.Condition.CanRetry)
        {
            throw new RunNotFailedException();
        }

        State = State with
        {
            Stage = State.CheckedCommit is null ? firstStage : State.Stage,
            Condition = new Queued(),
            Reason = null,
            FinishedAt = null
        };
    }

    /// <summary>The notice is stored and delivered only together with the change of the run that causes it.</summary>
    public void Owe(Notice notice) => _owed.Add(notice);

    public IReadOnlyList<Notice> TakeOwed()
    {
        Notice[] result = [.. _owed];
        _owed.Clear();
        return result;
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
