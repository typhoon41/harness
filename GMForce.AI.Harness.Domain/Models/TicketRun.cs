using GMForce.AI.Harness.Domain.Conditions;
using GMForce.AI.Harness.Domain.Exceptions;
using GMForce.NDDD.Concepts;

namespace GMForce.AI.Harness.Domain.Models;

/// <summary>One attempt at one ticket, from the first stage to the last.</summary>
public partial class TicketRun(Guid id, TicketRunState state) : Entity<Guid>(id)
{
    private readonly List<Notice> _owed = [];

    public TicketRunState State { get; private set; } = state;

    public bool IsFinished => State.Condition.IsFinished;

    /// <summary>False when the run is over, or when only a person can move it.</summary>
    public bool IsWorkable => !IsFinished && !State.Condition.IsWaitingForHuman;

    /// <summary>False while nobody knows yet what the ticket will touch.</summary>
    public bool IsEstimated => State.Fingerprint is not null;

    public bool IsPublished => State.PublishedCommit is not null;

    public decimal Cost => State.EarlierCost + State.SessionCost;

    public static TicketRun For(TicketIdentity ticket, string branch, string firstStage, DateTimeOffset now) =>
        new(Guid.CreateVersion7(now), new TicketRunState(ticket, branch, firstStage, new Queued(), now));

    public void Begin(DateTimeOffset now) => Change(State with { Condition = new InProgress(), StartedAt = State.StartedAt ?? now });

    public void Enter(string stage) => Change(State with { Stage = stage, Wait = null });

    /// <summary>Goes back to the first stage, because the ticket is not the one that was estimated.</summary>
    public void Restart(string firstStage) => Change(State with { Stage = firstStage, Round = State.Round + 1, Wait = null });

    public void Ask(Question question) => Change(State with { Condition = new WaitingForHuman(), Question = question, Wait = null });

    /// <summary>Ends the waiting. The run goes on with the stage as soon as there is a free slot.</summary>
    /// <param name="feedback">What the person wants changed or considered.</param>
    public void Settle(PersonAnswer answer, string stage, string feedback)
    {
        Rework(stage, feedback);
        StopWaiting();
        Change(State with { Reviews = State.Reviews.WithAnswer(answer), FailedTests = 0 });
    }

    /// <summary>Lets the stage that asked look at the ticket again, because the question may no longer matter.</summary>
    public void StopWaiting() => Change(State with { Condition = new Queued(), Question = null });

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
            Round = State.Round + 1,
            RepairRounds = 0,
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

    private void Finish(TicketRunState next, DateTimeOffset now) => Change(next with { FinishedAt = now, Question = null, Wait = null });

    private void Change(TicketRunState next)
    {
        if (IsFinished)
        {
            throw new RunFinishedException();
        }

        State = next;
    }
}
