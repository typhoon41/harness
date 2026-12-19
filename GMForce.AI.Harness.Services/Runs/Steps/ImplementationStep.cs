using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Enumerations;
using GMForce.AI.Harness.Domain.Exceptions;
using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Services.Settings;

namespace GMForce.AI.Harness.Services.Runs.Steps;

/// <summary>One round of work. A round with problems leaves the run here, so the next one checks the flag and the text again.</summary>
public class ImplementationStep(
    FlagGuard flag,
    IWorkspace workspace,
    ImplementationSession session,
    ChangeInspection inspection,
    RunNotices notices,
    HarnessSettings settings,
    TimeProvider clock) : IRunStep
{
    public bool Accepts(RunStatus status) => status == RunStatus.Implementing;

    public async Task Execute(TicketRun run, CancellationToken cancellationToken)
    {
        if (await flag.Confirm(run, cancellationToken) is not { } ticket)
        {
            return;
        }

        if (ticket.Fingerprint() != run.State.Fingerprint)
        {
            run.Check(clock.GetUtcNow());
            return;
        }

        var worktree = await workspace.Prepare(run.Id, run.State.Branch, cancellationToken);
        var report = await session.Advance(run, ticket, worktree, cancellationToken);
        if (report.IsBlocked())
        {
            run.SendBack(report.Summary, report.Missing, notices.SentBack(report.Summary, report.Missing), clock.GetUtcNow());
            return;
        }

        if (!report.Completed)
        {
            throw new RunFailedException($"Claude could not finish the ticket: {report.Summary}");
        }

        await Inspect(run, new PullRequestDraft(report.PullRequestTitle, report.PullRequestDescription), worktree, cancellationToken);
    }

    private async Task Inspect(TicketRun run, PullRequestDraft pullRequest, Worktree worktree, CancellationToken cancellationToken)
    {
        var changes = await workspace.Collect(worktree, cancellationToken);
        var problems = await inspection.Problems(changes, pullRequest, worktree, run.State.Ticket.Reference, cancellationToken);
        if (problems is null)
        {
            run.Publish(pullRequest, changes.Head);
            return;
        }

        if (!run.TryRepair(problems, settings.Claude.MaximumRepairRounds))
        {
            throw new RunFailedException($"The change still has problems after {run.State.RepairRounds} repair rounds.\n\n{problems}");
        }
    }
}
