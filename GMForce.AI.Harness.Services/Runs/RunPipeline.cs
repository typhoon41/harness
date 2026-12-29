using System.Diagnostics.CodeAnalysis;
using GMForce.AI.Harness.Agents;
using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Exceptions;
using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Services.Runs.Stages;
using Microsoft.Extensions.Logging;

namespace GMForce.AI.Harness.Services.Runs;

public partial class RunPipeline(
    IEnumerable<IStage> stages,
    StageChain chain,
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
                await Advance(run, cancellationToken);
            }
        }
        catch (Exception exception) when (!cancellationToken.IsCancellationRequested)
        {
            LogFailure(exception, run.Id, run.State.Ticket.Reference);
            var reason = exception is RunFailedException or AgentFailedException
                ? exception.Message
                : "An unexpected error stopped the run. The harness log has the details.";
            run.Fail(reason, clock.GetUtcNow());
            run.Owe(notices.Failed(run, reason));
            await journal.Save(run, cancellationToken);
        }

        if (!run.State.Condition.KeepsWorktree)
        {
            await workspace.Remove(run.Id, run.State.Branch, cancellationToken);
        }
    }

    public async Task Stop(TicketRun run, CancellationToken cancellationToken)
    {
        using var scope = RunScope(logger, run.Id, run.State.Ticket.Reference);
        run.Cancel("Stopped from the status page.", clock.GetUtcNow());
        run.Owe(notices.Stopped(run));
        await journal.Save(run, cancellationToken);
        await workspace.Remove(run.Id, run.State.Branch, cancellationToken);
    }

    private async Task Advance(TicketRun run, CancellationToken cancellationToken)
    {
        run.Begin(clock.GetUtcNow());
        LogStage(run.Id, run.State.Ticket.Reference, run.State.Stage);
        var outcome = await stages.Single(stage => stage.Name == run.State.Stage).Execute(run, cancellationToken);
        outcome.Apply(run, chain, clock.GetUtcNow());
        await journal.Save(run, cancellationToken);
    }

    [LoggerMessage(LogLevel.Information, "Run {RunId} for {Reference}: {Stage}")]
    private partial void LogStage(Guid runId, string reference, string stage);

    [LoggerMessage(LogLevel.Error, "Run {RunId} for {Reference} failed")]
    private partial void LogFailure(Exception exception, Guid runId, string reference);
}
