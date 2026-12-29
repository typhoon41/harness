using System.Diagnostics.CodeAnalysis;
using GMForce.AI.Harness.Agents;
using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Exceptions;
using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Services.Decisions;
using GMForce.AI.Harness.Services.Notices;
using GMForce.AI.Harness.Services.Settings;
using Microsoft.Extensions.Logging;

namespace GMForce.AI.Harness.Services.Runs;

public partial class RunPipeline(
    CurrentStage stage,
    StageChain chain,
    IAllowance allowance,
    IWorkspace workspace,
    RunNotices notices,
    RunJournal journal,
    DecisionLog decisions,
    HarnessSettings settings,
    TimeProvider clock,
    ILogger<RunPipeline> logger)
{
    [SuppressMessage("Design", "CA1031:Do not catch general exception types",
        Justification = "Whatever breaks one run must end that run with a notice on its ticket, not the harness.")]
    public async Task Process(TicketRun run, CancellationToken cancellationToken)
    {
        try
        {
            while (run.IsWorkable)
            {
                await Advance(run, cancellationToken);
            }
        }
        catch (Exception exception) when (!cancellationToken.IsCancellationRequested)
        {
            await Fail(run, exception, cancellationToken);
        }

        if (!run.State.Condition.KeepsWorktree)
        {
            await Clean(run, cancellationToken);
        }
    }

    public async Task Stop(TicketRun run, CancellationToken cancellationToken)
    {
        const string reason = "Stopped from the status page.";
        decisions.Add(run, new Decision(Decision.Person, "stop the run", reason));
        run.Cancel(reason, clock.GetUtcNow());
        run.Owe(notices.Stopped(run));
        await journal.Save(run, cancellationToken);
        await Clean(run, cancellationToken);
    }

    private async Task Advance(TicketRun run, CancellationToken cancellationToken)
    {
        using var labels = RunLabels.Begin(logger, run, run.State.Stage);
        await allowance.WaitUntilOpen(cancellationToken);
        if (run.State.Wait is null)
        {
            LogStage(run.State.Stage, run.State.Round);
        }

        run.Begin(clock.GetUtcNow());
        var outcome = await stage.Execute(run, cancellationToken);
        if (outcome.IsNewsFor(run))
        {
            decisions.Add(run, outcome.Decision);
        }

        outcome.Apply(run, chain, clock.GetUtcNow());
        await journal.Save(run, cancellationToken);
        if (run.State.Wait is not null)
        {
            await Task.Delay(settings.PollInterval, clock, cancellationToken);
        }
    }

    private async Task Fail(TicketRun run, Exception exception, CancellationToken cancellationToken)
    {
        using var labels = RunLabels.Begin(logger, run, run.State.Stage);
        LogFailure(exception);
        var reason = exception is RunFailedException or AgentFailedException
            ? exception.Message
            : "An unexpected error stopped the run. The harness log has the details.";
        decisions.Add(run, new Decision(Decision.Harness, "give the run up", reason));
        run.Fail(reason, clock.GetUtcNow());
        run.Owe(notices.Failed(run, reason));
        await journal.Save(run, cancellationToken);
    }

    private async Task Clean(TicketRun run, CancellationToken cancellationToken)
    {
        using var labels = RunLabels.Begin(logger, run, run.State.Stage);
        await workspace.Remove(run.Id, run.State.Branch, cancellationToken);
    }

    [LoggerMessage(LogLevel.Information, "{Stage} starts, round {Round}")]
    private partial void LogStage(string stage, int round);

    [LoggerMessage(LogLevel.Error, "The run failed")]
    private partial void LogFailure(Exception exception);
}
