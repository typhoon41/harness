using System.Text;
using System.Text.Json.Nodes;
using GMForce.AI.Harness.StandIn.Scenario;

namespace GMForce.AI.Harness.StandIn.Boards;

internal static class BoardsEndpoints
{
    private const string SignInPage = "<html>Sign in</html>";

    public static void MapBoards(this WebApplication application)
    {
        var expected = $"Basic {Convert.ToBase64String(Encoding.UTF8.GetBytes($":{application.Configuration["Tokens:Tickets"]}"))}";
        var items = application.MapGroup("/organisation/{project}/_apis/wit");
        // The real service answers a refused token with a sign-in page.
        _ = items.AddEndpointFilter(async (context, next) =>
            context.HttpContext.Request.Headers.Authorization == expected ? await next(context) : Results.Content(SignInPage, "text/html", null, 203));
        _ = items.MapPost("/wiql", (Board board) => new { workItems = board.Tagged(Rehearsal.Flag).Select(item => new { id = item.Id }) });
        _ = items.MapGet("/workitems/{id:int}", (int id, Board board) => board.Find(id) is { } item ? Results.Ok(item.ToResponse()) : Results.NotFound());
        _ = items.MapGet("/workItems/{id:int}/comments", (int id, Board board, TimeProvider clock) =>
            board.Find(id) is { } item ? Results.Ok(item.CommentsToResponse(clock.GetUtcNow())) : Results.NotFound());
        _ = items.MapPost("/workItems/{id:int}/comments", (int id, JsonObject comment, Board board) =>
        {
            board.Comment(id, comment["text"]?.ToString() ?? "");
            return Results.Ok(new { id });
        });
        _ = items.MapPatch("/workitems/{id:int}", Untag);
    }

    private static async Task<IResult> Untag(int id, HttpRequest request, Board board)
    {
        var changes = await JsonNode.ParseAsync(request.Body) as JsonArray ?? [];
        var revision = changes[0]?["value"]?.GetValue<int>() ?? 0;
        return board.TryTag(id, revision, changes[1]?["value"]?.ToString() ?? "")
            ? Results.Ok(new { id })
            : Results.StatusCode(StatusCodes.Status412PreconditionFailed);
    }
}
