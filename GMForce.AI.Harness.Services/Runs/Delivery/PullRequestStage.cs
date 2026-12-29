using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Services.Decisions;
using GMForce.AI.Harness.Services.Notices;
using GMForce.AI.Harness.Services.Runs.Outcomes;

namespace GMForce.AI.Harness.Services.Runs.Delivery;

/// <summary>Has something to do only while the pull request is open. A person can merge or close it at any time.</summary>
public abstract class PullRequestStage(IPullRequests pullRequests, Patience patience, RunNotices notices) : OutsideStage(patience)
{
    protected sealed override async Task<StageOutcome> Look(TicketRun run, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(run);
        if (run.MergeCommit is { } known)
        {
            return GoOn(known);
        }

        if (run.State.PullRequestUrl is not { } address)
        {
            throw new InvalidOperationException($"Run {run.Id} is in {Name} without a pull request.");
        }

        var status = await pullRequests.Look(address, cancellationToken);
        if (status.MergeCommit is { } commit)
        {
            return Merged(run, address, commit);
        }

        return status.IsOpen
            ? await WorkOnOpen(run, address, status, cancellationToken)
            : new Withdraw("The pull request was closed without being merged.");
    }

    protected abstract Task<StageOutcome> WorkOnOpen(TicketRun run, Uri address, PullRequestStatus status, CancellationToken cancellationToken);

    protected StageOutcome Merged(TicketRun run, Uri address, string commit)
    {
        ArgumentNullException.ThrowIfNull(run);
        run.Merge(commit);
        run.Owe(notices.Merged(run, address, commit));
        return GoOn(commit);
    }

    private static Advance GoOn(string commit) =>
        new(new Decision(Decision.Harness, "the change is merged", $"The change is in the base branch as commit {commit}."));
}
