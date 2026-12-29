using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Services.Decisions;
using GMForce.AI.Harness.Services.Notices;
using GMForce.AI.Harness.Services.Runs.Outcomes;

namespace GMForce.AI.Harness.Services.Runs.Stages;

/// <summary>Tells people that the accepted change waits for them to merge it.</summary>
public class HandoverStage(RunNotices notices) : IStage
{
    public const string StageName = "Handover";

    public string Name => StageName;

    public Task<StageOutcome> Execute(TicketRun run, CancellationToken cancellationToken)
    {
        if (run.State.PullRequestUrl is not { } address)
        {
            throw new InvalidOperationException($"Run {run.Id} is handed over without a pull request.");
        }

        foreach (var notice in notices.ReadyToMerge(run, address))
        {
            run.Owe(notice);
        }

        return Task.FromResult<StageOutcome>(new Advance(new Decision(Decision.Harness, "hand the pull request over", "Only a person merges it.")));
    }
}
