using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Services.Settings;

namespace GMForce.AI.Harness.GitHub;

public class GitHubCommitChecks(GitHubClient client, HarnessSettings harness) : ICommitChecks
{
    // Every one of them costs two requests per look.
    private const int NewestCommits = 10;

    public async Task<IReadOnlyList<CommitCheck>> ReportedFor(string commit, CancellationToken cancellationToken)
    {
        var runs = await client.Send(HttpMethod.Get, $"commits/{commit}/check-runs?filter=latest&per_page=100", null, cancellationToken);
        var status = await client.Send(HttpMethod.Get, $"commits/{commit}/status?per_page=100", null, cancellationToken);
        return
        [
            .. runs.GetProperty("check_runs").EnumerateArray().Select(ReportedCheck.OfRun),
            .. status.GetProperty("statuses").EnumerateArray().Select(ReportedCheck.OfStatus)
        ];
    }

    public async Task<IReadOnlyList<string>> CommitsAfter(string commit, CancellationToken cancellationToken)
    {
        var range = $"{commit}...{Uri.EscapeDataString(harness.Repository.BaseBranch)}";
        var comparison = await client.Send(HttpMethod.Get, $"compare/{range}", null, cancellationToken);
        return [.. comparison.GetProperty("commits").EnumerateArray().Select(later => later.Text("sha")).TakeLast(NewestCommits).Reverse()];
    }
}
