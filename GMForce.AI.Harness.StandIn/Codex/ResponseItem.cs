using System.Text.Json.Nodes;
using GMForce.AI.Harness.StandIn.Scenario;

namespace GMForce.AI.Harness.StandIn.Codex;

/// <summary>Turns a rehearsed answer into what an OpenAI model would send. It has one tool for everything: code that runs commands.</summary>
internal static class ResponseItem
{
    private const string Rules = "~/.codex/plugins/cache/toolkit/conventions/*/skills";

    private static readonly Dictionary<string, Func<JsonNode, string>> Commands = new()
    {
        ["Bash"] = input => $"{input["command"]}",
        ["Skill"] = input => $"cat {Rules}/{$"{input["skill"]}".Split(':')[^1]}/SKILL.md",
        ["Write"] = input => $"cat > {input["file_path"]} <<'END'\n{input["content"]}END"
    };

    public static JsonObject For(JsonObject block) => block["name"]?.ToString() switch
    {
        null => Message($"{block["text"]}"),
        Answers.AnswerTool => Message(block["input"]?.ToJsonString() ?? ""),
        var tool => Call(Commands[tool](block["input"] ?? new JsonObject()))
    };

    private static JsonObject Message(string text) => new()
    {
        ["type"] = "message",
        ["id"] = $"msg_{Guid.NewGuid():N}",
        ["role"] = "assistant",
        ["content"] = new JsonArray(new JsonObject { ["type"] = "output_text", ["text"] = text, ["annotations"] = new JsonArray() })
    };

    private static JsonObject Call(string command) => new()
    {
        ["type"] = "custom_tool_call",
        ["id"] = $"ctc_{Guid.NewGuid():N}",
        ["call_id"] = $"call_{Guid.NewGuid():N}",
        ["name"] = "exec",
        ["input"] = $"text(await tools.exec_command({new JsonObject { ["cmd"] = command }.ToJsonString()}))"
    };
}
