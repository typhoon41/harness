using GMForce.AI.Harness.Agents;
using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Exceptions;
using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Services.Decisions;
using GMForce.AI.Harness.Services.Runs;

namespace GMForce.AI.Harness.Services.Scheduling;

public class RunControl(
    ITicketRunRetrievalRepository runs,
    IUsagePauseRetrievalRepository pauses,
    INoticeModificationRepository notices,
    RunJournal journal,
    RunPipeline pipeline,
    DecisionLog decisions,
    StageChain chain,
    RunScheduler scheduler,
    OrchestratorCondition condition,
    IAgentActivity activity,
    ActiveTracker tracker,
    TimeProvider clock) : IRunControl
{
    private const int ShownRuns = 100;

    public async Task<Overview> Observe(CancellationToken cancellationToken)
    {
        var recent = await runs.Recent(ShownRuns, cancellationToken);
        var pause = await pauses.Current(cancellationToken);
        return new Overview(condition.LastPoll, condition.Problem, pause.IsActive(clock.GetUtcNow()) ? pause.ResumesAt : null,
            [.. recent.Select(run => new ObservedRun(run, ActivityOf(run)))]);
    }

    public async Task<bool> Retry(Guid runId, CancellationToken cancellationToken)
    {
        if (await FindWorkable(runId, cancellationToken) is not { } run)
        {
            return false;
        }

        run.Retry(chain.First);
        decisions.Add(run, new Decision(Decision.Person, "try the run again", "Asked for on the status page."));
        await notices.RemoveAllOf(run.Id, cancellationToken);
        await journal.Save(run, cancellationToken);
        scheduler.Wake();
        return true;
    }

    public async Task<bool> Cancel(Guid runId, CancellationToken cancellationToken)
    {
        if (await scheduler.Stop(runId))
        {
            return true;
        }

        if (await FindWorkable(runId, cancellationToken) is not { } run)
        {
            return false;
        }

        if (run.IsFinished)
        {
            throw new RunFinishedException();
        }

        await pipeline.Stop(run, cancellationToken);
        scheduler.Wake();
        return true;
    }

    private string? ActivityOf(TicketRun run) => run.IsFinished || tracker.Owns(run)
        ? activity.Latest(run.Id)
        : $"Waits until {run.State.Ticket.Tracker} is the ticket source again.";

    private async Task<TicketRun?> FindWorkable(Guid runId, CancellationToken cancellationToken)
    {
        var run = await runs.Find(runId, cancellationToken);
        return run is null || tracker.Owns(run) ? run : throw new RunOfOtherTrackerException(run.State.Ticket.Tracker);
    }
}
