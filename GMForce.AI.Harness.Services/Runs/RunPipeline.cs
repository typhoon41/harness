using System.Diagnostics.CodeAnalysis;
using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Enumerations;
using GMForce.AI.Harness.Domain.Exceptions;
using GMForce.AI.Harness.Domain.Models;
using Microsoft.Extensions.Logging;

namespace GMForce.AI.Harness.Services.Runs;

public partial class RunPipeline(
    IEnumerable<IRunStep> steps,
    IWorkspace workspace,
    RunNotices notices,
    RunJournal journal,
    TimeProvider clock,
    ILogger<RunPipeline> logger)
{
    // Everything logged while a run is processed carries both, so one search in the log finds the whole run.
    private static readonly Func<ILogger, Guid, string, IDisposable?> RunScope =
        LoggerMessage.DefineScope<Guid, string>("Run {RunId} for {Reference}");

    [SuppressMessage("Design", "CA1031:Do not catch general exception types",
        Justification = "Whatever breaks one run must end that run with a notice on its ticket, not the harness.")]
    public async Task Process(TicketRun run, CancellationToken cancellationToken)
    {
        using var scope = RunScope(logger, run.Id, run.State.Ticket.Reference);
        try
        {
            while (!run.IsFinished)
            {
                LogStep(run.Id, run.State.Ticket.Reference, run.State.Status);
                await steps.Single(step => step.Accepts(run.State.Status)).Execute(run, cancellationToken);
                await journal.Save(run, cancellationToken);
            }
        }
        catch (Exception exception) when (!cancellationToken.IsCancellationRequested)
        {
            LogFailure(exception, run.Id, run.State.Ticket.Reference);
            var reason = exception is RunFailedException ? exception.Message : "An unexpected error stopped the run. The harness log has the details.";
            run.Fail(reason, notices.Failed(reason), clock.GetUtcNow());
            await journal.Save(run, cancellationToken);
        }

        // A failed run keeps its worktree, so somebody can look at it before retrying.
        if (run.State.Status != RunStatus.Failed)
        {
            await workspace.Remove(run.Id, run.State.Branch, cancellationToken);
        }
    }

    public async Task Stop(TicketRun run, CancellationToken cancellationToken)
    {
        using var scope = RunScope(logger, run.Id, run.State.Ticket.Reference);
        run.Cancel("Stopped from the status page.", notices.Stopped(), clock.GetUtcNow());
        await journal.Save(run, cancellationToken);
        await workspace.Remove(run.Id, run.State.Branch, cancellationToken);
    }

    [LoggerMessage(LogLevel.Information, "Run {RunId} for {Reference}: {Status}")]
    private partial void LogStep(Guid runId, string reference, RunStatus status);

    [LoggerMessage(LogLevel.Error, "Run {RunId} for {Reference} failed")]
    private partial void LogFailure(Exception exception, Guid runId, string reference);
}
