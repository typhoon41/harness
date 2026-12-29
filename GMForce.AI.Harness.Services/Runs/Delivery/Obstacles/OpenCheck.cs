using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Services.Runs.Outcomes;
using GMForce.AI.Harness.Services.Settings;

namespace GMForce.AI.Harness.Services.Runs.Delivery.Obstacles;

/// <summary>A required check has failed or is not finished.</summary>
public class OpenCheck(ICommitChecks checks, TestDeploymentSettings settings, ITemplateLibrary templates, MergeRepair repair, Patience patience)
    : IMergeObstacle
{
    public async Task<StageOutcome?> Find(TicketRun run, PullRequestStatus status, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(status);
        var reported = await checks.ReportedFor(status.Head, cancellationToken);
        CommitCheck[] required = [.. reported.Where(check => settings.RequiredChecks.Contains(check.Name))];
        CommitCheck[] failed = [.. required.Where(check => check.HasFailed)];
        if (failed.Length > 0)
        {
            return repair.Order(run, $"These checks failed: {string.Join(", ", failed.Select(check => check.Name))}.", Feedback(status.Head, failed));
        }

        string[] open = [.. settings.RequiredChecks.Except(required.Where(check => check.IsFinished).Select(check => check.Name))];
        return open.Length > 0 ? patience.WaitFor(run, $"these checks on commit {status.Head}: {string.Join(", ", open)}") : null;
    }

    private string Feedback(string commit, IReadOnlyList<CommitCheck> failed) => templates.Render("failed-checks", new Dictionary<string, string>
    {
        ["commit"] = commit,
        ["checks"] = string.Join("\n", failed.Select(check => $"- {check.Name}: {check.Summary} {check.Address}".TrimEnd()))
    });
}
