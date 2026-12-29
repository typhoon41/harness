using GMForce.AI.Harness.Agents;
using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Exceptions;
using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Services.Decisions;
using GMForce.AI.Harness.Services.Notices;
using GMForce.AI.Harness.Services.Runs.Outcomes;
using GMForce.AI.Harness.Services.Usage;

namespace GMForce.AI.Harness.Services.Runs.Stages;

/// <summary>Decides whether the ticket can be implemented without asking anybody, how hard it is, and who does the later stages.</summary>
public class EstimationStage(
    ITicketSource tickets,
    IWorkspace workspace,
    PatientAgent agent,
    AgentSelection selection,
    ITemplateLibrary templates,
    RunNotices notices,
    RunJournal journal) : FlaggedStage(tickets)
{
    public const string StageName = "Estimation";

    public override string Name => StageName;

    protected override async Task<StageOutcome> Work(TicketRun run, Ticket ticket, CancellationToken cancellationToken)
    {
        run.StartOver();
        await journal.Save(run, cancellationToken);

        var worktree = await ReadyWorktree(run, cancellationToken);
        var estimator = selection.For(run);
        var answer = await agent.Ask(Question(run, ticket, worktree, estimator), cancellationToken);
        run.Spend(answer.SessionCost);
        return Judge(run, ticket, estimator.Name, (Estimate)answer.Content);
    }

    /// <summary>Unpublished work on an earlier text is thrown away. Published work stays, because its pull request is open.</summary>
    private async Task<Worktree> ReadyWorktree(TicketRun run, CancellationToken cancellationToken)
    {
        if (!run.IsPublished)
        {
            await RefuseForeignBranch(run.State.Branch, cancellationToken);
            await workspace.Remove(run.Id, run.State.Branch, cancellationToken);
        }

        return await workspace.Prepare(run.Id, run.State.Branch, cancellationToken);
    }

    private async Task RefuseForeignBranch(string branch, CancellationToken cancellationToken)
    {
        if (await workspace.IsPublished(branch, cancellationToken))
        {
            throw new RunFailedException($"The branch '{branch}' already exists in the remote repository. Merge or delete it, then retry.");
        }
    }

    private AgentRequest Question(TicketRun run, Ticket ticket, Worktree worktree, AgentProfile estimator) =>
        new(run.Id, worktree.Folder, AgentSession.Create(), estimator, templates.Render("estimation", new Dictionary<string, string>
        {
            ["ticket"] = ticket.Text(),
            ["agents"] = selection.Offer(run)
        }), typeof(Estimate));

    private StageOutcome Judge(TicketRun run, Ticket ticket, string estimator, Estimate estimate)
    {
        if (estimate.IsSendingBack())
        {
            return new SendBack(estimator, estimate.Summary, estimate.Missing, notices.SentBack(run, estimate.Summary, estimate.Missing));
        }

        if (!estimate.Ready)
        {
            throw new RunFailedException("The estimation refused the ticket without naming a missing detail.");
        }

        run.Accept(ticket.Fingerprint(), estimate, selection.Settle(run, estimator, estimate.Choices));
        return new Advance(new Decision(estimator, $"the ticket is ready, complexity {estimate.Complexity} of 10",
            $"{estimate.Summary} {estimate.ComplexityReason} Likely paths: {string.Join(", ", estimate.LikelyPaths)}"));
    }
}
