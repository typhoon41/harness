using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Services.Decisions;
using GMForce.AI.Harness.Services.Notices;
using GMForce.AI.Harness.Services.Runs.Outcomes;
using GMForce.AI.Harness.Services.Runs.Reviews;

namespace GMForce.AI.Harness.Services.Runs.Stages;

/// <summary>Pushes the checked commit and opens the pull request, or adds to the one that is open.</summary>
public class PublishingStage(
    ITicketSource tickets,
    IWorkspace workspace,
    IPullRequests pullRequests,
    ReviewText texts,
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
        var address = await pullRequests.Open(run.State.Branch, pullRequest.Title, texts.Description(run.State, pullRequest), cancellationToken);
        run.Publish(address, commit);
        run.Owe(notices.Described(run));
        return new Advance(new Decision(Decision.Harness, $"the pull request {address} is up to date", $"Commit {commit} is pushed."));
    }
}
