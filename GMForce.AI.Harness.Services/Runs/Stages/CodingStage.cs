using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Exceptions;
using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Services.Runs.Outcomes;
using GMForce.AI.Harness.Services.Settings;

namespace GMForce.AI.Harness.Services.Runs.Stages;

/// <summary>One round of work. A round that leaves problems is repeated, so the next one checks the flag and the text again.</summary>
public class CodingStage(
    ITicketSource tickets,
    IWorkspace workspace,
    CodingSession session,
    ChangeInspection inspection,
    RunNotices notices,
    HarnessSettings settings) : FlaggedStage(tickets)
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
        var report = await session.Advance(run, ticket, worktree, cancellationToken);
        if (report.IsBlocked())
        {
            return new SendBack(report.Summary, report.Missing, notices.SentBack(run, report.Summary, report.Missing));
        }

        if (!report.Completed)
        {
            throw new RunFailedException($"The agent could not finish the ticket: {report.Summary}");
        }

        return await Inspect(run, new PullRequestDraft(report.PullRequestTitle, report.PullRequestDescription), worktree, cancellationToken);
    }

    private async Task<StageOutcome> Inspect(TicketRun run, PullRequestDraft pullRequest, Worktree worktree, CancellationToken cancellationToken)
    {
        var changes = await workspace.Collect(worktree, cancellationToken);
        var problems = await inspection.Problems(changes, pullRequest, worktree, run.State.Ticket.Reference, cancellationToken);
        if (problems is null)
        {
            run.Propose(pullRequest, changes.Head);
            return new Advance();
        }

        return run.TryRepair(problems, settings.Claude.MaximumRepairRounds)
            ? new Repeat()
            : throw new RunFailedException($"The change still has problems after {run.State.RepairRounds} repair rounds.\n\n{problems}");
    }
}
