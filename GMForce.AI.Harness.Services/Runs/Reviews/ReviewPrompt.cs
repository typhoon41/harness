using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Services.Runs.Stages;

namespace GMForce.AI.Harness.Services.Runs.Reviews;

/// <summary>What a reviewer is told. A later round gets only the new commits and the open findings, which costs far less.</summary>
public class ReviewPrompt(ITemplateLibrary templates, AgentSelection selection, ReviewText texts)
{
    public string For(TicketRun run, Ticket ticket, Worktree worktree) => templates.Render("review", new Dictionary<string, string>
    {
        ["scope"] = Scope(run.State, worktree),
        ["agents"] = selection.Offer(run, CodingStage.StageName),
        ["ticket"] = ticket.Text()
    });

    private string Scope(TicketRunState state, Worktree worktree) => state is { ReviewedCommit: { } reviewed } && state.Reviews.Latest() is { } latest
        ? templates.Render("review-again", new Dictionary<string, string>
        {
            ["range"] = $"{reviewed}..HEAD",
            ["everything"] = $"{worktree.Base}...HEAD",
            ["exchange"] = texts.Exchange(latest)
        })
        : templates.Render("review-first", new Dictionary<string, string> { ["range"] = $"{worktree.Base}...HEAD" });
}
