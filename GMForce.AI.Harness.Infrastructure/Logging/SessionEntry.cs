namespace GMForce.AI.Harness.Infrastructure.Logging;

/// <summary>One thing that happened in an agent's session.</summary>
/// <param name="Kind">The same words for every provider where the same thing happened, so one search finds all of them.</param>
public record SessionEntry(string Kind, string Content)
{
    public static SessionEntry Prompt(string text) => new("Prompt", text);

    public static SessionEntry Text(string text) => new("Text", text);

    public static SessionEntry Thinking(string text) => new("Thinking", text);

    public static SessionEntry ToolCall(string call) => new("ToolCall", call);

    public static SessionEntry ToolResult(string result, bool isError) => new(isError ? "ToolError" : "ToolResult", result);

    /// <summary>For whatever is no message.</summary>
    public static SessionEntry Output(string line) => new("Output", line);
}
