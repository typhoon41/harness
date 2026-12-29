using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Services.Decisions;
using GMForce.AI.Harness.Services.Runs.Outcomes;

namespace GMForce.AI.Harness.Services.Runs.Stages;

/// <summary>Pushes the checked commit and opens the pull request.</summary>
public class PublishingStage(
    ITicketSource tickets,
    IWorkspace workspace,
    IPullRequestPublisher pullRequests,
    RunNotices notices) : FlaggedStage(tickets)
{
    public const string StageName = "Publishing";

    public override string Name => StageName;

    protected override async Task<StageOutcome> Work(TicketRun run, Ticket ticket, CancellationToken cancellationToken)
    {
        if (run.State is not { PullRequest: { } pullRequest, CheckedCommit: { } commit })
        {
            throw new InvalidOperationException($"Run {run.Id} is publishing without a checked change.");
        }

        await workspace.Push(run.State.Branch, commit, cancellationToken);
        var address = await pullRequests.Open(run.State.Branch, pullRequest.Title, pullRequest.Body(run.State.Ticket.Reference), cancellationToken);
        run.Publish(address);
        run.Owe(notices.Completed(run, address));
        return new Advance(new Decision(Decision.Harness, $"the pull request {address} is open", $"Commit {commit} is pushed."));
    }
}
