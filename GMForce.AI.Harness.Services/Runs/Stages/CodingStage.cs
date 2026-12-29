using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Exceptions;
using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Services.Decisions;
using GMForce.AI.Harness.Services.Runs.Outcomes;
using GMForce.AI.Harness.Services.Settings;
using Microsoft.Extensions.Logging;

namespace GMForce.AI.Harness.Services.Runs.Stages;

/// <summary>One round of work. A round that leaves problems is repeated, so the next one checks the flag and the text again.</summary>
public partial class CodingStage(
    ITicketSource tickets,
    IWorkspace workspace,
    CodingSession session,
    AgentSelection selection,
    ChangeInspection inspection,
    RunNotices notices,
    DecisionLog decisions,
    HarnessSettings settings,
    ILogger<CodingStage> logger) : FlaggedStage(tickets)
{
    public const string StageName = "Coding";

    public override string Name => StageName;

    protected override async Task<StageOutcome> Work(TicketRun run, Ticket ticket, CancellationToken cancellationToken)
    {
        if (ticket.Fingerprint() != run.State.Fingerprint)
        {
            return new Restart();
        }

        var worktree = await workspace.Prepare(run.Id, run.State.Branch, cancellationToken);
        var coder = selection.For(run);
        var report = await session.Advance(run, ticket, worktree, coder, cancellationToken);
        if (report.IsBlocked())
        {
            return new SendBack(coder.Name, report.Summary, report.Missing, notices.SentBack(run, report.Summary, report.Missing));
        }

        if (!report.Completed)
        {
            throw new RunFailedException($"The agent could not finish the ticket: {report.Summary}");
        }

        decisions.Add(run, new Decision(coder.Name, "the change is finished", report.Summary));
        var pullRequest = new PullRequestDraft(report.PullRequestTitle, report.PullRequestDescription);
        return await Inspect(run, coder.Name, pullRequest, worktree, cancellationToken);
    }

    private async Task<StageOutcome> Inspect(TicketRun run, string coder, PullRequestDraft pullRequest, Worktree worktree,
        CancellationToken cancellationToken)
    {
        var changes = await workspace.Collect(worktree, cancellationToken);
        var problems = await inspection.Problems(changes, pullRequest, worktree, run.State.Ticket.Reference, cancellationToken);
        if (problems is null)
        {
            run.Propose(pullRequest, changes.Head);
            return new Advance(new Decision(Decision.Harness, "the change may be published", $"Every check passed for commit {changes.Head}."));
        }

        LogProblems(coder, problems);
        return run.CanRepair(settings.Claude.MaximumRepairRounds)
            ? new Repair(problems)
            : throw new RunFailedException($"The change still has problems after {run.State.RepairRounds} repair rounds.\n\n{problems}");
    }

    [LoggerMessage(LogLevel.Information, "The change of {Agent} has problems:\n{Problems}")]
    private partial void LogProblems(string agent, string problems);
}
