using System.Text.Json.Nodes;

namespace GMForce.AI.Harness.StandIn.Codex;

/// <summary>Turns a request to OpenAI's Responses API into one to Claude's messages API, so that one scenario is enough for both.</summary>
internal static class ResponsesRequest
{
    private static readonly Dictionary<string, Func<JsonObject, JsonObject>> Forms = new()
    {
        ["message"] = item => Message(item["role"]?.ToString() ?? "", TextOf(item)),
        ["custom_tool_call"] = item => Message("assistant", item.ToJsonString()),
        ["custom_tool_call_output"] = item => Message("user", item.ToJsonString())
    };

    public static JsonObject AsMessages(JsonNode body) => new()
    {
        ["model"] = body["model"]?.ToString(),
        ["tools"] = new JsonArray(),
        ["messages"] = new JsonArray([.. body["input"]?.AsArray().OfType<JsonObject>().SelectMany(Read) ?? []])
    };

    private static IEnumerable<JsonObject> Read(JsonObject item) =>
        Forms.TryGetValue(item["type"]?.ToString() ?? "", out var form) ? [form(item)] : [];

    private static string TextOf(JsonObject item) =>
        string.Join('\n', item["content"]?.AsArray().Select(part => part?["text"]?.ToString()) ?? []);

    private static JsonObject Message(string role, string text) => new() { ["role"] = role, ["content"] = text };
}
