using System.Globalization;
using System.Text.Json.Nodes;
using GMForce.AI.Harness.StandIn.Scenario;

namespace GMForce.AI.Harness.StandIn.Claude;

/// <summary>The part of Claude's messages API that Claude Code needs.</summary>
internal static class ClaudeEndpoints
{
    private const int LimitSeconds = 5;
    private const string LimitHeader = "anthropic-ratelimit-unified-";

    public static void MapClaude(this WebApplication application) => application.MapPost("/v1/messages", async (
        HttpContext context, Conversations conversations, IConfiguration configuration, TimeProvider clock) =>
    {
        if (context.Request.Headers.Authorization != $"Bearer {configuration["Tokens:Claude"]}")
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return;
        }
        var request = new MessageRequest(await JsonNode.ParseAsync(context.Request.Body) ?? new JsonObject());
        if (conversations.IsLimited(request))
        {
            await Refuse(context.Response, clock.GetUtcNow().AddSeconds(LimitSeconds));
            return;
        }
        await Send(context.Response, request, conversations.Answer(request));
    });

    private static Task Refuse(HttpResponse response, DateTimeOffset reset)
    {
        var resetSeconds = reset.ToUnixTimeSeconds().ToString(CultureInfo.InvariantCulture);
        response.StatusCode = StatusCodes.Status429TooManyRequests;
        response.Headers[$"{LimitHeader}status"] = "rejected";
        response.Headers[$"{LimitHeader}reset"] = resetSeconds;
        response.Headers[$"{LimitHeader}representative-claim"] = "five_hour";
        response.Headers[$"{LimitHeader}5h-status"] = "rejected";
        response.Headers[$"{LimitHeader}5h-reset"] = resetSeconds;
        response.Headers[$"{LimitHeader}5h-utilization"] = "1.0";
        return response.WriteAsJsonAsync(new { type = "error", error = new { type = "rate_limit_error", message = "The allowance is spent." } });
    }

    private static async Task Send(HttpResponse response, MessageRequest request, JsonObject block)
    {
        response.ContentType = "text/event-stream";
        var isTool = block["type"]?.ToString() == "tool_use";
        await Event(response, "message_start", new JsonObject { ["message"] = Message(request.Model) });
        await Event(response, "content_block_start", new JsonObject { ["index"] = 0, ["content_block"] = isTool ? EmptyTool(block) : Answers.Text("") });
        await Event(response, "content_block_delta", new JsonObject
        {
            ["index"] = 0,
            ["delta"] = isTool
                ? new JsonObject { ["type"] = "input_json_delta", ["partial_json"] = block["input"]?.ToJsonString() }
                : new JsonObject { ["type"] = "text_delta", ["text"] = block["text"]?.ToString() }
        });
        await Event(response, "content_block_stop", new JsonObject { ["index"] = 0 });
        await Event(response, "message_delta", new JsonObject
        {
            ["delta"] = new JsonObject { ["stop_reason"] = isTool ? "tool_use" : "end_turn", ["stop_sequence"] = null },
            ["usage"] = new JsonObject { ["output_tokens"] = 5 }
        });
        await Event(response, "message_stop", []);
    }

    private static JsonObject Message(string model) => new()
    {
        ["id"] = $"msg_{Guid.NewGuid():N}",
        ["type"] = "message",
        ["role"] = "assistant",
        ["model"] = model,
        ["content"] = new JsonArray(),
        ["stop_reason"] = null,
        ["stop_sequence"] = null,
        ["usage"] = new JsonObject { ["input_tokens"] = 10, ["output_tokens"] = 1 }
    };

    private static JsonObject EmptyTool(JsonObject block) => new()
    {
        ["type"] = "tool_use",
        ["id"] = $"toolu_{Guid.NewGuid():N}",
        ["name"] = block["name"]?.ToString(),
        ["input"] = new JsonObject()
    };

    private static Task Event(HttpResponse response, string kind, JsonObject data)
    {
        data["type"] = kind;
        return response.WriteAsync($"event: {kind}\ndata: {data.ToJsonString()}\n\n");
    }
}
