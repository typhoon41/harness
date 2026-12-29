using System.Globalization;
using System.Text;
using System.Text.Json.Nodes;
using GMForce.AI.Harness.StandIn.Scenario;

namespace GMForce.AI.Harness.StandIn.GitHub;

internal static class GitHubEndpoints
{
    private const string TokenUser = "x-access-token";

    public static void MapGitHub(this WebApplication application)
    {
        var token = application.Configuration["Tokens:GitHub"];
        var api = application.MapGroup($"/repos/{RemoteRepository.Name}").AddEndpointFilter(Require($"Bearer {token}"));
        MapPullRequests(api);
        api.MapMerges();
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

    private static void MapPullRequests(IEndpointRouteBuilder repository)
    {
        _ = repository.MapGet("/pulls", (string head, PullRequests pullRequests) =>
            pullRequests.Opened.Where(open => open.MergeCommit is null && head.EndsWith($":{open.Head}", StringComparison.Ordinal)));
        _ = repository.MapPost("/pulls", (PlayedPullRequest pullRequest, PullRequests pullRequests) => pullRequests.Open(pullRequest));
        _ = repository.MapPatch("/pulls/{number:int}", (int number, JsonObject changes, PullRequests pullRequests) =>
            pullRequests.Describe(number, TextOf(changes, "title"), TextOf(changes, "body")));
        _ = repository.MapPost("/issues/{number:int}/comments", (int number, JsonObject comment, PullRequests pullRequests) =>
            pullRequests.Comment(number, TextOf(comment, "body")));
        _ = repository.MapGet("/issues/{number:int}/comments", (int number, PullRequests pullRequests) =>
            pullRequests.CommentsOn(number).Select(ToResponse));
        // The owner writes only below the pull request.
        _ = repository.MapGet("/pulls/{number:int}/reviews", (int number) => Array.Empty<object>());
        _ = repository.MapGet("/pulls/{number:int}/comments", (int number) => Array.Empty<object>());
    }

    /// <summary>GitHub's times have no fractions of a second.</summary>
    private static object ToResponse(PlayedComment comment) => new
    {
        created_at = comment.Time.UtcDateTime.ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", CultureInfo.InvariantCulture),
        body = comment.Text,
        user = new { login = Owner.Account }
    };

    private static string TextOf(JsonObject content, string name) => content[name]?.ToString() ?? "";

    private static Func<EndpointFilterInvocationContext, EndpointFilterDelegate, ValueTask<object?>> Require(string authorization) =>
        async (context, next) => context.HttpContext.Request.Headers.Authorization == authorization ? await next(context) : Results.Unauthorized();
}
