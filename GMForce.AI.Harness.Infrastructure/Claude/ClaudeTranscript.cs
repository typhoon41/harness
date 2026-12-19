using System.Text.Json;
using GMForce.AI.Harness.Domain.Claude;

namespace GMForce.AI.Harness.Infrastructure.Claude;

/// <summary>Collects what matters from the messages Claude Code prints while it works.</summary>
public class ClaudeTranscript(AnswerSchema schema)
{
    private const int TooManyRequests = 429;
    private const int Overloaded = 529;
    private const string UnknownSession = "No conversation found";
    private readonly List<string> _otherOutput = [];
    private JsonElement? _result;
    private DateTimeOffset? _resetsAt;

    public bool LacksSession => _otherOutput.Any(line => line.Contains(UnknownSession, StringComparison.OrdinalIgnoreCase));

    /// <summary>Reads a line and returns what Claude is doing, when the line tells.</summary>
    public string? Add(string line)
    {
        if (Parse(line) is not { } message)
        {
            _otherOutput.Add(line);
            return null;
        }
        switch (Text(message, "type"))
        {
            case "result":
                _result = message;
                return null;
            case "rate_limit_event":
                _resetsAt = Reset(message);
                return null;
            case "assistant":
                return Activity(message);
            default:
                return null;
        }
    }

    public ClaudeOutcome Outcome()
    {
        if (_result is not { } result)
        {
            return new ClaudeFailure($"Claude ended without an answer. {string.Join(" ", _otherOutput.TakeLast(5))}".Trim());
        }
        if (result.TryGetProperty("is_error", out var isError) && isError.ValueKind == JsonValueKind.True)
        {
            return IsRefusedForNow(result) ? new UsageSpent(_resetsAt) : new ClaudeFailure($"Claude reported an error: {Describe(result)}");
        }
        return result.TryGetProperty("structured_output", out var content) && schema.Read(content) is { } answer
            ? new ClaudeAnswer(answer, Cost(result))
            : new ClaudeFailure($"Claude's answer does not have the requested form ({Text(result, "subtype")}).");
    }

    /// <summary>Tools Claude asked for and was refused, so the tool list in the settings can be completed.</summary>
    public IReadOnlyList<string> RefusedTools() =>
        _result is { } result && result.TryGetProperty("permission_denials", out var denials) && denials.ValueKind == JsonValueKind.Array
            ? [.. denials.EnumerateArray().Select(denial => Text(denial, "tool_name")).OfType<string>().Distinct()]
            : [];

    private static bool IsRefusedForNow(JsonElement result) =>
        Text(result, "api_error") == "usage_limit_reached"
        || (result.TryGetProperty("api_error_status", out var status) && status.ValueKind == JsonValueKind.Number
            && status.GetInt32() is TooManyRequests or Overloaded);

    private static string? Describe(JsonElement result) => Text(result, "result") ?? Text(result, "subtype");

    private static decimal Cost(JsonElement result) =>
        result.TryGetProperty("total_cost_usd", out var cost) && cost.ValueKind == JsonValueKind.Number ? cost.GetDecimal() : 0;

    private static DateTimeOffset? Reset(JsonElement message) =>
        message.TryGetProperty("rate_limit_info", out var info) && Text(info, "status") == "rejected"
        && info.TryGetProperty("resetsAt", out var seconds) && seconds.ValueKind == JsonValueKind.Number
            ? DateTimeOffset.FromUnixTimeSeconds(seconds.GetInt64())
            : null;

    private static string? Activity(JsonElement message) =>
        message.TryGetProperty("message", out var body) && body.TryGetProperty("content", out var content) && content.ValueKind == JsonValueKind.Array
            ? content.EnumerateArray().Select(DescribeBlock).LastOrDefault(activity => activity is not null)
            : null;

    private static string? DescribeBlock(JsonElement block) => Text(block, "type") switch
    {
        "tool_use" => $"Uses {Text(block, "name")}",
        "text" => Text(block, "text")?.Split('\n')[0],
        _ => null
    };

    private static string? Text(JsonElement element, string name) =>
        element.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() : null;

    private static JsonElement? Parse(string line)
    {
        try
        {
            var element = JsonElement.Parse(line);
            return element.ValueKind == JsonValueKind.Object ? element : null;
        }
        catch (JsonException)
        {
            return null;
        }
    }
}
