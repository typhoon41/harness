using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Exceptions;
using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Services.Decisions;
using GMForce.AI.Harness.Services.Humans;
using GMForce.AI.Harness.Services.Notices;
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
    HumanGate gate,
    RunNotices notices,
    DecisionLog decisions,
    HarnessSettings settings,
    ILogger<CodingStage> logger) : EstimatedStage(tickets)
{
    public const string StageName = "Coding";

    public override string Name => StageName;

    protected override async Task<StageOutcome> WorkOnEstimated(TicketRun run, Ticket ticket, CancellationToken cancellationToken)
    {
        var worktree = await workspace.Prepare(run.Id, run.State.Branch, cancellationToken);
        var coder = selection.For(run);
        var report = await session.Advance(run, ticket, worktree, coder, cancellationToken);
        if (report.IsBlocked() || !report.Completed)
        {
            return GiveUp(run, coder.Name, report);
        }

        decisions.Add(run, new Decision(coder.Name, "the change is finished", report.Summary));
        return await Inspect(run, coder.Name, report, worktree, cancellationToken);
    }

    /// <summary>Once people can see the change, the ticket is not sent back any more: they are asked how to go on with it.</summary>
    private StageOutcome GiveUp(TicketRun run, string coder, ImplementationReport report)
    {
        if (report.IsBlocked() && !run.IsPublished)
        {
            return new SendBack(coder, report.Summary, report.Missing, notices.SentBack(run, report.Summary, report.Missing));
        }

        var reason = string.IsNullOrWhiteSpace(report.HumanReason) ? report.Summary : report.HumanReason;
        return gate.Ask(run, coder, $"{coder} stopped the work: {reason}\n\n{notices.List(report.Missing)}".TrimEnd(), Name);
    }

    private async Task<StageOutcome> Inspect(TicketRun run, string coder, ImplementationReport report, Worktree worktree,
        CancellationToken cancellationToken)
    {
        var pullRequest = new PullRequestDraft(report.PullRequestTitle, report.PullRequestDescription);
        var changes = await workspace.Collect(worktree, cancellationToken);
        if (await inspection.Problems(run, changes, pullRequest, worktree, cancellationToken) is { } problems)
        {
            LogProblems(coder, problems);
            return run.CanRepair(settings.Claude.MaximumRepairRounds)
                ? new Repair(problems)
                : throw new RunFailedException($"The change still has problems after {run.State.RepairRounds} repair rounds.\n\n{problems}");
        }

        run.Propose(pullRequest, changes.Head, report.Summary, string.IsNullOrWhiteSpace(report.HumanReason) ? null : report.HumanReason);
        run.Choose(selection.Settle(run, coder, report.Choices));
        return new Advance(new Decision(Decision.Harness, "the change may be published", $"Every check passed for commit {changes.Head}."));
    }

    [LoggerMessage(LogLevel.Information, "The change of {Agent} has problems:\n{Problems}")]
    private partial void LogProblems(string agent, string problems);
}
