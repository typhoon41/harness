using GMForce.AI.Harness.Agents;
using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Services.Decisions;
using GMForce.AI.Harness.Services.Runs.Stages;
using GMForce.AI.Harness.Services.Usage;
using Microsoft.Extensions.Logging;

namespace GMForce.AI.Harness.Services.Runs.Reviews;

/// <summary>Asks every chosen reviewer at the same time and answers with one round.</summary>
public partial class ReviewPanel(
    PatientAgent agent,
    AgentSelection selection,
    ReviewPrompt prompt,
    DecisionLog decisions,
    ILogger<ReviewPanel> logger)
{
    public async Task<ReviewRound> Judge(TicketRun run, Ticket ticket, Worktree worktree, CancellationToken cancellationToken)
    {
        if (run.State.PublishedCommit is not { } commit)
        {
            throw new InvalidOperationException($"Run {run.Id} is reviewed without a published commit.");
        }

        var question = prompt.For(run, ticket, worktree);
        var answers = await Task.WhenAll(selection.AllFor(run).Select(reviewer => Ask(run, worktree, reviewer, question, cancellationToken)));
        foreach (var (review, cost) in answers)
        {
            run.Pay(cost);
            Record(run, review);
        }

        return new ReviewRound(run.State.Round, commit, [.. answers.Select(answer => answer.Review)]);
    }

    private async Task<(AgentReview Review, decimal Cost)> Ask(TicketRun run, Worktree worktree, AgentProfile reviewer, string question,
        CancellationToken cancellationToken)
    {
        var request = new AgentRequest(run.Id, worktree.Folder, AgentSession.Create(), reviewer, question, typeof(ReviewReport));
        var answer = await agent.Ask(request, cancellationToken);
        return (new AgentReview(reviewer.Name, (ReviewReport)answer.Content), answer.SessionCost);
    }

    private void Record(TicketRun run, AgentReview review)
    {
        foreach (var finding in review.Report.Findings)
        {
            LogFinding(review.Agent, finding.Blocking, finding.Place, finding.What, finding.Why, finding.Suggestion);
        }

        decisions.Add(run, new Decision(review.Agent, review.Report.Verdict(), review.Report.Reason()));
        run.Choose(selection.Settle(run, review.Agent, review.Report.Choices, CodingStage.StageName));
    }

    [LoggerMessage(LogLevel.Information, "{Agent} found (blocking: {Blocking}) at '{Place}': {What} | because: {Why} | suggestion: {Suggestion}")]
    private partial void LogFinding(string agent, bool blocking, string place, string what, string why, string suggestion);
}
