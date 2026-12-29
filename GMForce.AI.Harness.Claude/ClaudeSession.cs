using System.Text.Json;
using GMForce.AI.Harness.Infrastructure.Agents;
using GMForce.AI.Harness.Infrastructure.Logging;

namespace GMForce.AI.Harness.Claude;

/// <summary>Turns what Claude Code prints into entries of the session log. Whatever has no form of its own there keeps the form it was printed in.</summary>
public static class ClaudeSession
{
    public static IReadOnlyList<SessionEntry> Read(string line)
    {
        if (AgentMessage.Parse(line) is not { } message)
        {
            return [SessionEntry.Output(line)];
        }

        return message.Find("message")?.Find("content") is { ValueKind: JsonValueKind.Array } content
            ? [.. content.EnumerateArray().Select(ReadBlock)]
            : [new(message.TextOf("type") ?? "Output", message.GetRawText())];
    }

    private static SessionEntry ReadBlock(JsonElement block) => block.TextOf("type") switch
    {
        "text" when block.TextOf("text") is { } text => SessionEntry.Text(text),
        "thinking" when block.TextOf("thinking") is { } thinking => SessionEntry.Thinking(thinking),
        "tool_use" when block.Find("input") is { } input => SessionEntry.ToolCall($"{block.TextOf("name")} {input.GetRawText()}"),
        "tool_result" when block.Find("content") is { } content => SessionEntry.ToolResult(Result(content), IsError(block)),
        var type => new(type ?? "Output", block.GetRawText())
    };

    private static bool IsError(JsonElement block) => block.Find("is_error") is { ValueKind: JsonValueKind.True };

    private static string Result(JsonElement content)
    {
        if (content.ValueKind == JsonValueKind.String)
        {
            return content.GetString() ?? "";
        }

        string?[] texts = content.ValueKind == JsonValueKind.Array ? [.. content.EnumerateArray().Select(block => block.TextOf("text"))] : [null];
        return texts.Contains(null) ? content.GetRawText() : string.Join("\n", texts);
    }
}
