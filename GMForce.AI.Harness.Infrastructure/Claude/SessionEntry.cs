using System.Text.Json;

namespace GMForce.AI.Harness.Infrastructure.Claude;

/// <summary>One thing that happened in a session. Whatever has no form of its own here keeps the form Claude Code printed.</summary>
public record SessionEntry(string Kind, string Content)
{
    public static SessionEntry Prompt(string prompt) => new("Prompt", prompt);

    public static IReadOnlyList<SessionEntry> ReadFrom(string line)
    {
        try
        {
            var message = JsonElement.Parse(line);
            return message.ValueKind == JsonValueKind.Object ? ReadMessage(message) : [new("Output", line)];
        }
        catch (JsonException)
        {
            return [new("Output", line)];
        }
    }

    private static IReadOnlyList<SessionEntry> ReadMessage(JsonElement message) =>
        message.TryGetProperty("message", out var body) && body.ValueKind == JsonValueKind.Object
        && body.TryGetProperty("content", out var content) && content.ValueKind == JsonValueKind.Array
            ? [.. content.EnumerateArray().Select(ReadBlock)]
            : [new(Text(message, "type") ?? "Output", message.GetRawText())];

    private static SessionEntry ReadBlock(JsonElement block) => Text(block, "type") switch
    {
        "text" when Text(block, "text") is { } text => new("Text", text),
        "thinking" when Text(block, "thinking") is { } thinking => new("Thinking", thinking),
        "tool_use" when block.TryGetProperty("input", out var input) => new("ToolCall", $"{Text(block, "name")} {input.GetRawText()}"),
        "tool_result" when block.TryGetProperty("content", out var content) => new(IsError(block) ? "ToolError" : "ToolResult", Result(content)),
        var type => new(type ?? "Output", block.GetRawText())
    };

    private static bool IsError(JsonElement block) => block.TryGetProperty("is_error", out var isError) && isError.ValueKind == JsonValueKind.True;

    private static string Result(JsonElement content)
    {
        if (content.ValueKind == JsonValueKind.String)
        {
            return content.GetString() ?? "";
        }
        string?[] texts = content.ValueKind == JsonValueKind.Array ? [.. content.EnumerateArray().Select(block => Text(block, "text"))] : [null];
        return texts.Contains(null) ? content.GetRawText() : string.Join("\n", texts);
    }

    private static string? Text(JsonElement element, string name) =>
        element.ValueKind == JsonValueKind.Object && element.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String
            ? value.GetString()
            : null;
}
