using System.Text;

namespace GMForce.AI.Harness.StandIn.GitHub;

internal static class GitHubEndpoints
{
    private const string TokenUser = "x-access-token";

    public static void MapGitHub(this WebApplication application)
    {
        var token = application.Configuration["Tokens:GitHub"];
        var pulls = $"/repos/{RemoteRepository.Name}/pulls";
        _ = application.MapGet(pulls, (string head, PullRequests pullRequests) =>
            pullRequests.Opened.Where(pullRequest => head.EndsWith($":{pullRequest.Head}", StringComparison.Ordinal)))
            .AddEndpointFilter(Require($"Bearer {token}"));
        _ = application.MapPost(pulls, (PlayedPullRequest pullRequest, PullRequests pullRequests) => pullRequests.Open(pullRequest))
            .AddEndpointFilter(Require($"Bearer {token}"));
        var basic = $"Basic {Convert.ToBase64String(Encoding.UTF8.GetBytes($"{TokenUser}:{token}"))}";
        _ = application.Map($"/{RemoteRepository.Name}/{{**path}}", (HttpContext context, RemoteRepository repository) =>
        {
            if (context.Request.Headers.Authorization == basic)
            {
                return GitHttpBackend.Serve(context, repository);
            }
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return Task.CompletedTask;
        });
    }

    private static Func<EndpointFilterInvocationContext, EndpointFilterDelegate, ValueTask<object?>> Require(string authorization) =>
        async (context, next) => context.HttpContext.Request.Headers.Authorization == authorization ? await next(context) : Results.Unauthorized();
}
