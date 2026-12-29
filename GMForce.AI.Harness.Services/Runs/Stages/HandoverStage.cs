using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Services.Decisions;
using GMForce.AI.Harness.Services.Notices;
using GMForce.AI.Harness.Services.Runs.Delivery;
using GMForce.AI.Harness.Services.Runs.Outcomes;

namespace GMForce.AI.Harness.Services.Runs.Stages;

/// <summary>The end of every run. When the harness does not merge, people are told that the accepted change waits for them.</summary>
public class HandoverStage(IPullRequests pullRequests, Patience patience, RunNotices notices) : PullRequestStage(pullRequests, patience, notices)
{
    public const string StageName = "Handover";
    private readonly RunNotices _notices = notices;

    public override string Name => StageName;

    protected override Task<StageOutcome> WorkOnOpen(TicketRun run, Uri address, PullRequestStatus status, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(run);
        foreach (var notice in _notices.ReadyToMerge(run, address))
        {
            run.Owe(notice);
        }

        return Task.FromResult<StageOutcome>(new Advance(new Decision(Decision.Harness, "hand the pull request over", "Only a person merges it.")));
    }
}
