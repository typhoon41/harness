using GMForce.AI.Harness.Domain.Claude;
using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Enumerations;
using GMForce.AI.Harness.Domain.Exceptions;
using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Services.Settings;
using GMForce.AI.Harness.Services.Usage;

namespace GMForce.AI.Harness.Services.Runs.Steps;

public class ReadinessStep(
    FlagGuard flag,
    IWorkspace workspace,
    PatientClaude claude,
    ITemplateLibrary templates,
    RunNotices notices,
    RunJournal journal,
    HarnessSettings settings,
    TimeProvider clock) : IRunStep
{
    public bool Accepts(RunStatus status) => status == RunStatus.Queued || status == RunStatus.Checking;

    public async Task Execute(TicketRun run, CancellationToken cancellationToken)
    {
        if (await flag.Confirm(run, cancellationToken) is not { } ticket)
        {
            return;
        }

        run.Check(clock.GetUtcNow());
        await journal.Save(run, cancellationToken);

        var worktree = await FreshWorktree(run, cancellationToken);
        var answer = await claude.Ask(Question(ticket, worktree), cancellationToken);
        run.Spend(answer.SessionCost);
        Judge(run, ticket, (ReadinessVerdict)answer.Content);
    }

    private async Task<Worktree> FreshWorktree(TicketRun run, CancellationToken cancellationToken)
    {
        if (await workspace.IsPublished(run.State.Branch, cancellationToken))
        {
            throw new RunFailedException(
                $"The branch '{run.State.Branch}' already exists in the remote repository. Merge or delete it, then retry.");
        }

        await workspace.Remove(run.Id, run.State.Branch, cancellationToken);
        return await workspace.Prepare(run.Id, run.State.Branch, cancellationToken);
    }

    private ClaudeRequest Question(Ticket ticket, Worktree worktree) =>
        new(worktree, new ClaudeSession(Guid.NewGuid(), false), settings.Claude.Readiness(settings.Models),
            templates.Render("readiness", new Dictionary<string, string> { ["ticket"] = ticket.Text() }), typeof(ReadinessVerdict));

    private void Judge(TicketRun run, Ticket ticket, ReadinessVerdict verdict)
    {
        if (verdict.IsSendingBack())
        {
            run.SendBack(verdict.Summary, verdict.Missing, notices.SentBack(verdict.Summary, verdict.Missing), clock.GetUtcNow());
            return;
        }

        if (!verdict.Ready)
        {
            throw new RunFailedException("The readiness check refused the ticket without naming a missing detail.");
        }

        run.Accept(ticket.Fingerprint());
    }
}
