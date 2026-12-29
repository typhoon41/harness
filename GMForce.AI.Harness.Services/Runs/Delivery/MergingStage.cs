using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Services.Notices;
using GMForce.AI.Harness.Services.Runs.Delivery.Obstacles;
using GMForce.AI.Harness.Services.Runs.Outcomes;
using GMForce.AI.Harness.Services.Settings;

namespace GMForce.AI.Harness.Services.Runs.Delivery;

/// <summary>Merges exactly the reviewed commit as soon as nothing is in the way.</summary>
public class MergingStage(
    IPullRequests pullRequests,
    Patience patience,
    RunNotices notices,
    MergeObstacles obstacles,
    TestDeploymentSettings settings) : PullRequestStage(pullRequests, patience, notices)
{
    public const string StageName = "Merging";
    private readonly IPullRequests _pullRequests = pullRequests;

    public override string Name => StageName;

    protected override async Task<StageOutcome> WorkOnOpen(TicketRun run, Uri address, PullRequestStatus status, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(status);
        return await obstacles.First(run, status, cancellationToken)
            ?? Merged(run, address, await _pullRequests.Merge(address, status.Head, settings.MergeMethod, cancellationToken));
    }
}
