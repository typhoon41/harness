using GMForce.AI.Harness.GitHub;
using GMForce.AI.Harness.Services.Settings;
using GMForce.AI.Harness.Tests.Host;

namespace GMForce.AI.Harness.Tests.GitHub;

/// <summary>A GitHub repository with one open pull request that nobody has written on.</summary>
internal sealed class FakedGitHub : IDisposable
{
    private readonly FakedSite _site = new("/repos/owner/project/");

    public FakedGitHub()
    {
        Put("issues/7/comments");
        Put("pulls/7/comments");
        Put("pulls/7/reviews");
    }

    public static Uri PullRequest => new("https://github.com/owner/project/pull/7");

    public string[] Changes => _site.Changes;

    public GitHubPullRequests PullRequests()
    {
        var repository = new RepositorySettings { Url = new Uri("https://github.com/owner/project.git"), BaseBranch = "main" };
        var harness = new HarnessSettings { Repository = repository };
        var settings = new GitHubSettings { ApiUrl = new Uri("https://api.github.example"), Token = "a-token" };
        return new GitHubPullRequests(new GitHubClient(_site.Clients(), settings, harness), harness);
    }

    /// <param name="address">Relative to the repository. For the answer to a change it starts with the method.</param>
    public void Put(string address, params object[] content) => _site.Put(address, content);

    public void PutOne(string address, object content) => _site.Put(address, content);

    public void Dispose() => _site.Dispose();
}
