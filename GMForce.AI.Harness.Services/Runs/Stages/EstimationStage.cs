using GMForce.AI.Harness.Agents;
using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Exceptions;
using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Services.Runs.Outcomes;
using GMForce.AI.Harness.Services.Settings;
using GMForce.AI.Harness.Services.Usage;

namespace GMForce.AI.Harness.Services.Runs.Stages;

/// <summary>Decides whether the ticket can be implemented without asking anybody.</summary>
public class EstimationStage(
    ITicketSource tickets,
    IWorkspace workspace,
    PatientAgent agent,
    ITemplateLibrary templates,
    RunNotices notices,
    RunJournal journal,
    HarnessSettings settings) : FlaggedStage(tickets)
{
    public const string StageName = "Estimation";

    public override string Name => StageName;

    protected override async Task<StageOutcome> Work(TicketRun run, Ticket ticket, CancellationToken cancellationToken)
    {
        run.StartOver();
        await journal.Save(run, cancellationToken);

        var worktree = await FreshWorktree(run, cancellationToken);
        var answer = await agent.Ask(Question(ticket, worktree), cancellationToken);
        run.Spend(answer.SessionCost);
        return Judge(run, ticket, (ReadinessVerdict)answer.Content);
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

    private AgentRequest Question(Ticket ticket, Worktree worktree) =>
        new(worktree.RunId, worktree.Folder, AgentSession.Create(), settings.Claude.Readiness(settings.Models),
            templates.Render("readiness", new Dictionary<string, string> { ["ticket"] = ticket.Text() }), typeof(ReadinessVerdict));

    private StageOutcome Judge(TicketRun run, Ticket ticket, ReadinessVerdict verdict)
    {
        if (verdict.IsSendingBack())
        {
            return new SendBack(verdict.Summary, verdict.Missing, notices.SentBack(run, verdict.Summary, verdict.Missing));
        }

        if (!verdict.Ready)
        {
            throw new RunFailedException("The readiness check refused the ticket without naming a missing detail.");
        }

        run.Accept(ticket.Fingerprint());
        return new Advance();
    }
}
