using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Services.Decisions;
using GMForce.AI.Harness.Services.Humans;
using GMForce.AI.Harness.Services.Runs.Outcomes;
using GMForce.AI.Harness.Services.Settings;

namespace GMForce.AI.Harness.Services.Runs.Delivery;

/// <summary>
/// Waits until the build server has brought the change to the test environment. It may do so with a later commit, because it can
/// build several merges at once.
/// </summary>
public class TestDeploymentStage(ICommitChecks checks, Patience patience, HumanGate gate, TestDeploymentSettings settings) : OutsideStage(patience)
{
    public const string StageName = "TestDeployment";

    // Every commit costs two requests, so older ones are looked at only now and then, and before a person is asked.
    private const int NewestCommits = 10;

    private readonly Patience _patience = patience;

    public override string Name => StageName;

    protected override async Task<StageOutcome> Look(TicketRun run, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(run);
        var merge = run.MergeCommit ?? throw new InvalidOperationException($"Run {run.Id} waits for a deployment without a merged change.");
        var later = await checks.CommitsAfter(merge, cancellationToken);
        var newest = _patience.IsDueForThoroughLook(run) ? later : [.. later.Take(NewestCommits)];
        var outcome = Judge(run, merge, await Reported([.. newest, merge], cancellationToken));
        return outcome is AskHuman && newest.Count < later.Count
            ? Judge(run, merge, await Reported([.. later, merge], cancellationToken))
            : outcome;
    }

    /// <summary>Stops at the first success, because any of these commits contains the change.</summary>
    private async Task<IReadOnlyList<ReportedDeployment>> Reported(IEnumerable<string> commits, CancellationToken cancellationToken)
    {
        List<ReportedDeployment> result = [];
        foreach (var commit in commits)
        {
            var reported = await checks.ReportedFor(commit, cancellationToken);
            result.AddRange(reported.Where(check => check.Name == settings.DeployedCheck).Take(1).Select(check => new ReportedDeployment(commit, check)));
            if (result is [.., { Check.HasSucceeded: true }])
            {
                break;
            }
        }

        return result;
    }

    /// <param name="deployments">The newest one first.</param>
    private StageOutcome Judge(TicketRun run, string merge, IReadOnlyList<ReportedDeployment> deployments)
    {
        if (deployments.FirstOrDefault(deployment => deployment.Check.HasSucceeded) is { } success)
        {
            return new Advance(new Decision(Decision.Harness, "the change is on the test environment",
                $"{success.Check.Name} succeeded for commit {success.Commit}."));
        }

        return deployments is [{ Check: { HasFailed: true } failed }, ..]
            ? gate.Ask(run, Decision.Harness, $"The deployment to the test environment failed: {failed.Name} {failed.Address}\n\n{failed.Summary}", Name)
            : _patience.WaitFor(run, $"{settings.DeployedCheck} on commit {merge} or a later one");
    }
}
