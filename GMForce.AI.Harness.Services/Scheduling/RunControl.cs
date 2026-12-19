using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Exceptions;
using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Services.Runs;

namespace GMForce.AI.Harness.Services.Scheduling;

public class RunControl(
    ITicketRunRetrievalRepository runs,
    IUsagePauseRetrievalRepository pauses,
    RunJournal journal,
    RunPipeline pipeline,
    RunScheduler scheduler,
    OrchestratorCondition condition,
    IRunActivity activity,
    TimeProvider clock) : IRunControl
{
    private const int ShownRuns = 100;

    public async Task<Overview> Observe(CancellationToken cancellationToken)
    {
        var recent = await runs.Recent(ShownRuns, cancellationToken);
        var pause = await pauses.Current(cancellationToken);
        return new Overview(condition.LastPoll, condition.Problem, pause.IsActive(clock.GetUtcNow()) ? pause.ResumesAt : null,
            [.. recent.Select(run => new ObservedRun(run, activity.Latest(run.Id)))]);
    }

    public async Task<bool> Retry(Guid runId, CancellationToken cancellationToken)
    {
        if (await runs.Find(runId, cancellationToken) is not { } run)
        {
            return false;
        }

        run.Retry();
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

        if (await runs.Find(runId, cancellationToken) is not { } run)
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
}
