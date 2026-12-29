using GMForce.AI.Harness.Agents;
using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Services.Humans;
using GMForce.AI.Harness.Services.Pickup;

namespace GMForce.AI.Harness.Services.Scheduling;

public class RunObserver(
    ITicketRunRetrievalRepository runs,
    IUsagePauseRetrievalRepository pauses,
    OrchestratorCondition condition,
    PickupMemory pickup,
    HumanGate gate,
    IAgentActivity activity,
    ActiveTracker tracker,
    TimeProvider clock) : IRunObserver
{
    private const int ShownRuns = 100;

    public async Task<Overview> Observe(CancellationToken cancellationToken)
    {
        var recent = await runs.Recent(ShownRuns, cancellationToken);
        var pause = await pauses.Current(cancellationToken);
        return new Overview(condition.LastPoll, condition.Problem, pause.IsActive(clock.GetUtcNow()) ? pause.ResumesAt : null,
            pickup.WhyClosed.Length > 0 ? pickup.WhyClosed : null, [.. recent.Select(run => new ObservedRun(run, ActivityOf(run)))]);
    }

    private string? ActivityOf(TicketRun run)
    {
        if (!run.IsFinished && !tracker.Owns(run))
        {
            return $"Waits until {run.State.Ticket.Tracker} is the ticket source again.";
        }

        if (run.State.Wait is { } wait)
        {
            return $"Waits for {wait.What}";
        }

        return activity.Latest(run.Id) ?? (run.State.Question is null ? null : gate.HowToAnswer(run));
    }
}
