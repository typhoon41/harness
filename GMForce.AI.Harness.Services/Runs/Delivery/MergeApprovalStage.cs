using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Services.Decisions;
using GMForce.AI.Harness.Services.Humans;
using GMForce.AI.Harness.Services.Notices;
using GMForce.AI.Harness.Services.Runs.Delivery.Obstacles;
using GMForce.AI.Harness.Services.Runs.Outcomes;

namespace GMForce.AI.Harness.Services.Runs.Delivery;

/// <summary>Leaves the merge to a person, who can also hand it back to the harness.</summary>
public class MergeApprovalStage(IPullRequests pullRequests, Patience patience, RunNotices notices, UnwantedChange unwanted, HumanGate gate)
    : PullRequestStage(pullRequests, patience, notices)
{
    public const string StageName = "MergeApproval";
    private const string Reason = "The agents accept this change. Merge it, or approve and the harness merges it.";

    public override string Name => StageName;

    protected override async Task<StageOutcome> WorkOnOpen(TicketRun run, Uri address, PullRequestStatus status,
        CancellationToken cancellationToken) =>
        await unwanted.Find(run, status, cancellationToken) ?? gate.Ask(run, Decision.Harness, Reason, MergingStage.StageName);
}
