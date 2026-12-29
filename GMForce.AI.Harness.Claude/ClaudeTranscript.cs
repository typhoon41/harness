using System.Text.Json;
using GMForce.AI.Harness.Agents;
using GMForce.AI.Harness.Infrastructure.Agents;
using GMForce.AI.Harness.Infrastructure.Logging;

namespace GMForce.AI.Harness.Claude;

/// <summary>Collects what matters from the messages Claude Code prints while it works.</summary>
/// <param name="content">Hides the token, because the answer ends up in comments and logs.</param>
public class ClaudeTranscript(AnswerSchema schema, LogContent content) : IAgentTranscript
{
    private const int TooManyRequests = 429;
    private const int Overloaded = 529;
    private const string UnknownSession = "No conversation found";
    private readonly List<string> _otherOutput = [];
    private readonly List<string> _skills = [];
    private JsonElement? _result;
    private DateTimeOffset? _resetsAt;

    public IReadOnlyList<string> LoadedSkills => [.. _skills.Distinct()];

    public IReadOnlyList<string> RefusedTools =>
        [.. _result?.ItemsOf("permission_denials").Select(denial => denial.TextOf("tool_name")).OfType<string>().Distinct() ?? []];

    public bool LacksSession => _otherOutput.Any(line => line.Contains(UnknownSession, StringComparison.OrdinalIgnoreCase));

    public IReadOnlyList<SessionEntry> Read(string line) => ClaudeSession.Read(line);

    public string? Add(string line)
    {
        var text = content.Hide(line);
        if (AgentMessage.Parse(text) is not { } message)
        {
            _otherOutput.Add(text);
            return null;
        }

        switch (message.TextOf("type"))
        {
            case "result":
                _result = message;
                return null;
            case "rate_limit_event":
                _resetsAt = Reset(message);
                return null;
            case "assistant":
                return Follow(new AssistantMessage(message));
            default:
                return null;
        }
    }

    public AgentOutcome Outcome()
    {
        if (_result is not { } result)
        {
            return new AgentFailure($"Claude ended without an answer. {string.Join(" ", _otherOutput.TakeLast(5))}".Trim());
        }

        if (result.Find("is_error") is { ValueKind: JsonValueKind.True })
        {
            return IsRefusedForNow(result) ? new UsageSpent(_resetsAt) : new AgentFailure($"Claude reported an error: {Describe(result)}");
        }

        return result.Find("structured_output") is { } output && schema.Read(output) is { } answer
            ? new AgentAnswer(answer, Cost(result))
            : new AgentFailure($"Claude's answer does not have the requested form ({result.TextOf("subtype")}).");
    }

    private static bool IsRefusedForNow(JsonElement result) =>
        result.TextOf("api_error") == "usage_limit_reached" || result.NumberOf("api_error_status") is TooManyRequests or Overloaded;

    private static string? Describe(JsonElement result) => result.TextOf("result") ?? result.TextOf("subtype");

    private static decimal Cost(JsonElement result) =>
        result.Find("total_cost_usd") is { ValueKind: JsonValueKind.Number } cost ? cost.GetDecimal() : 0;

    private static DateTimeOffset? Reset(JsonElement message) =>
        message.Find("rate_limit_info") is { } info && info.TextOf("status") == "rejected" && info.NumberOf("resetsAt") is > 0 and var seconds
            ? DateTimeOffset.FromUnixTimeSeconds(seconds)
            : null;

    private string? Follow(AssistantMessage message)
    {
        _skills.AddRange(message.LoadedSkills());
        return message.Activity();
    }
}
