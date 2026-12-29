using GMForce.AI.Harness.StandIn.Scenario;

namespace GMForce.AI.Harness.StandIn.GitHub;

/// <summary>Builds every commit and brings the base branch to the test environment.</summary>
internal sealed class BuildServer(RemoteRepository repository)
{
    private const string Build = "Build";
    private const string Deployment = "Deploy to test";

    public bool HasBuilt(string commit) => repository.SubjectOf(commit) != Rehearsal.UnbuildableCommit;

    public bool IsLive(string greeting) => repository.HasFile(repository.Deployed(), $"{greeting}.cs");

    /// <summary>Reports the build in GitHub's newer way.</summary>
    public object ChecksOf(string commit) => new
    {
        check_runs = new[]
        {
            new
            {
                name = Build,
                status = "completed",
                conclusion = HasBuilt(commit) ? "success" : "failure",
                html_url = "https://builds.example/1",
                output = new { title = "Rehearsed build", summary = (string?)null }
            }
        }
    };

    /// <summary>Reports the deployment in GitHub's older way. A commit that is not merged is never deployed.</summary>
    public object StatusOf(string commit) => new
    {
        statuses = repository.Contains(RemoteRepository.BaseBranch, commit)
            ? new[]
            {
                new
                {
                    context = Deployment,
                    state = repository.Contains(repository.Deployed(), commit) ? "success" : "pending",
                    description = "Rehearsed deployment",
                    target_url = "https://builds.example/2"
                }
            }
            : []
    };
}
