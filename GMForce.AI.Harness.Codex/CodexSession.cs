using System.Text.Json;
using GMForce.AI.Harness.Infrastructure.Agents;
using GMForce.AI.Harness.Infrastructure.Logging;

namespace GMForce.AI.Harness.Codex;

/// <summary>Turns what Codex prints into entries of the session log. Whatever has no form of its own there keeps the form it was printed in.</summary>
public static class CodexSession
{
    private static readonly Dictionary<(string, string?), Func<JsonElement, SessionEntry>> Forms = new()
    {
        [("item.started", "command_execution")] = item => SessionEntry.ToolCall(item.TextOf("command") ?? ""),
        [("item.completed", "command_execution")] =
            item => SessionEntry.ToolResult(item.TextOf("aggregated_output") ?? "", item.NumberOf("exit_code") != 0),
        [("item.completed", "agent_message")] = item => SessionEntry.Text(item.TextOf("text") ?? ""),
        [("item.completed", "reasoning")] = item => SessionEntry.Thinking(item.TextOf("text") ?? "")
    };

    public static SessionEntry Read(string line)
    {
        if (AgentMessage.Parse(line) is not { } message || message.TextOf("type") is not { } type)
        {
            return SessionEntry.Output(line);
        }

        return message.Find("item") is { } item && Forms.TryGetValue((type, item.TextOf("type")), out var form)
            ? form(item)
            : new SessionEntry(type, message.GetRawText());
    }
}
