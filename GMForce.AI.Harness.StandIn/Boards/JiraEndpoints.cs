using System.Globalization;
using System.Net;
using System.Text;
using System.Text.Json.Nodes;
using GMForce.AI.Harness.StandIn.Scenario;

namespace GMForce.AI.Harness.StandIn.Boards;

/// <summary>The part of Jira Cloud's REST API the harness needs, on the same board as the played Azure Boards.</summary>
internal static class JiraEndpoints
{
    private const string Email = "somebody@company.example";
    private const string Issue = $"/issue/{Board.JiraProject}-{{id:int}}";
    private const int PageSize = 3;

    public static void MapJira(this WebApplication application)
    {
        var expected = $"Basic {Convert.ToBase64String(Encoding.UTF8.GetBytes($"{Email}:{application.Configuration["Tokens:Tickets"]}"))}";
        var issues = application.MapGroup("/rest/api/3");
        // The real service refuses a token only here. Elsewhere its owner is an anonymous visitor, who sees nothing.
        _ = issues.MapGet("/myself", (HttpRequest request) =>
            request.Headers.Authorization == expected ? Results.Ok(new { emailAddress = Email }) : Results.Unauthorized());
        _ = issues.MapGet("/search/jql", (HttpRequest request, Board board, string? nextPageToken) =>
            Search(request.Headers.Authorization == expected ? [.. board.Tagged(Rehearsal.Flag).OrderBy(item => item.Priority)] : [], nextPageToken));
        var known = issues.MapGroup("").AddEndpointFilter(async (context, next) =>
            context.HttpContext.Request.Headers.Authorization == expected ? await next(context) : Results.NotFound());
        _ = known.MapGet(Issue, (int id, Board board) => board.Find(id) is { } item ? Results.Ok(item.ToIssue()) : Results.NotFound());
        _ = known.MapGet($"{Issue}/comment", (int id, Board board, TimeProvider clock) =>
            board.Find(id) is { } item ? Results.Ok(item.CommentsToIssue(clock.GetUtcNow())) : Results.NotFound());
        _ = known.MapPost($"{Issue}/comment", Comment);
        _ = known.MapPut(Issue, Unlabel);
    }

    private static IResult Search(PlayedWorkItem[] found, string? nextPageToken)
    {
        var start = int.Parse(nextPageToken ?? "0", CultureInfo.InvariantCulture);
        var page = found.Skip(start).Take(PageSize).Select(item => new { key = $"{Board.JiraProject}-{item.Id}" });
        return start + PageSize < found.Length
            ? Results.Ok(new { issues = page, nextPageToken = $"{start + PageSize}" })
            : Results.Ok(new { issues = page, isLast = true });
    }

    /// <summary>Version 3 of the API takes a document. It refuses the plain text of version 2.</summary>
    private static IResult Comment(int id, JsonObject comment, Board board)
    {
        if (comment["body"] is not JsonObject document || document["type"]?.ToString() != "doc")
        {
            return Results.BadRequest("Comment body is not valid!");
        }
        board.Comment(id, Render(document));
        return Results.Created((string?)null, new { id = $"{id}" });
    }

    private static IResult Unlabel(int id, JsonObject changes, Board board)
    {
        foreach (var change in changes["update"]?["labels"] as JsonArray ?? [])
        {
            board.Untag(id, change?["remove"]?.ToString() ?? "");
        }
        return Results.NoContent();
    }

    private static string Render(JsonNode? node)
    {
        var inside = node?["text"] is { } text
            ? WebUtility.HtmlEncode(text.ToString())
            : string.Concat((node?["content"] as JsonArray ?? []).Select(Render));
        return node?["type"]?.ToString() == "paragraph" ? $"<p>{inside}</p>" : inside;
    }
}
