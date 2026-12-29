using System.Text.Json.Nodes;
using GMForce.AI.Harness.StandIn.Claude;

namespace GMForce.AI.Harness.StandIn.Codex;

/// <summary>The part of OpenAI's Responses API that Codex needs.</summary>
internal static class CodexEndpoints
{
    public static void MapCodex(this WebApplication application) => application.MapPost("/openai-api/v1/responses", async (
        HttpContext context, Conversations conversations, IConfiguration configuration) =>
    {
        if (context.Request.Headers.Authorization != $"Bearer {configuration["Tokens:OpenAi"]}")
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return;
        }

        var request = new MessageRequest(ResponsesRequest.AsMessages(await JsonNode.ParseAsync(context.Request.Body) ?? new JsonObject()));
        if (conversations.IsLimited(request))
        {
            await Refuse(context.Response);
            return;
        }

        await Send(context.Response, ResponseItem.For(conversations.Answer(request)));
    });

    private static Task Refuse(HttpResponse response)
    {
        response.StatusCode = StatusCodes.Status429TooManyRequests;
        return response.WriteAsJsonAsync(new JsonObject
        {
            ["error"] = new JsonObject
            {
                ["message"] = "You exceeded your current quota, please check your plan and billing details.",
                ["type"] = "insufficient_quota",
                ["code"] = "insufficient_quota"
            }
        });
    }

    private static async Task Send(HttpResponse response, JsonObject item)
    {
        response.ContentType = "text/event-stream";
        var id = $"resp_{Guid.NewGuid():N}";
        await Event(response, "response.created", new JsonObject { ["response"] = new JsonObject { ["id"] = id } });
        await Event(response, "response.output_item.done", new JsonObject { ["output_index"] = 0, ["item"] = item });
        await Event(response, "response.completed", new JsonObject
        {
            ["response"] = new JsonObject
            {
                ["id"] = id,
                ["usage"] = new JsonObject
                {
                    ["input_tokens"] = 1000,
                    ["input_tokens_details"] = new JsonObject { ["cached_tokens"] = 200 },
                    ["output_tokens"] = 50,
                    ["output_tokens_details"] = new JsonObject { ["reasoning_tokens"] = 10 },
                    ["total_tokens"] = 1050
                }
            }
        });
    }

    private static Task Event(HttpResponse response, string kind, JsonObject data)
    {
        data["type"] = kind;
        return response.WriteAsync($"event: {kind}\ndata: {data.ToJsonString()}\n\n");
    }
}
