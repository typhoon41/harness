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
    private readonly Patience _patience = patience;

    public override string Name => StageName;

    protected override async Task<StageOutcome> Look(TicketRun run, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(run);
        var merge = run.MergeCommit ?? throw new InvalidOperationException($"Run {run.Id} waits for a deployment without a merged change.");
        CommitCheck? newest = null;
        foreach (var commit in await Candidates(merge, cancellationToken))
        {
            var check = (await checks.ReportedFor(commit, cancellationToken)).FirstOrDefault(check => check.Name == settings.DeployedCheck);
            if (check is { HasSucceeded: true })
            {
                return new Advance(new Decision(Decision.Harness, "the change is on the test environment", $"{check.Name} succeeded for commit {commit}."));
            }

            newest ??= check;
        }

        return newest is { HasFailed: true }
            ? gate.Ask(run, Decision.Harness, $"The deployment to the test environment failed: {newest.Name} {newest.Address}\n\n{newest.Summary}", Name)
            : _patience.WaitFor(run, $"{settings.DeployedCheck} on commit {merge} or a later one");
    }

    /// <summary>Every commit whose deployment contains the change, newest first.</summary>
    private async Task<IReadOnlyList<string>> Candidates(string merge, CancellationToken cancellationToken) =>
        [.. await checks.CommitsAfter(merge, cancellationToken), merge];
}
