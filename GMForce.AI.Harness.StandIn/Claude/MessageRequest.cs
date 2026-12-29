using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using GMForce.AI.Harness.StandIn.Scenario;

namespace GMForce.AI.Harness.StandIn.Claude;

/// <summary>A request to Claude's messages API, read for the assignment it belongs to and how far that one has come.</summary>
internal sealed partial class MessageRequest
{
    // The start of the tag around a ticket and of the one around several.
    private const string TicketMarker = "<ticket";
    private readonly JsonObject[] _messages;
    private readonly int _start;
    private readonly string _prompt;

    public MessageRequest(JsonNode body)
    {
        Model = body["model"]?.ToString() ?? "";
        _messages = [.. body["messages"]?.AsArray().OfType<JsonObject>() ?? []];
        _start = Array.FindLastIndex(_messages, message => IsFrom(message, "user") && TextOf(message).Contains(TicketMarker, StringComparison.Ordinal));
        _prompt = _start < 0 ? "" : TextOf(_messages[_start]);
        Rehearsal = body["tools"] is null ? null : Rehearsal.All.FirstOrDefault(rehearsal => _prompt.Contains($"# {rehearsal.Title}\n", StringComparison.Ordinal));
        Assignment = Assignment.In(_prompt);
        Selection = body["tools"] is null ? null : Scenario.Selection.AnswerTo(_prompt);
    }

    public string Model { get; }

    public Rehearsal? Rehearsal { get; }

    public Assignment? Assignment { get; }

    /// <summary>The answer to the question which ticket is next. Null for any other request.</summary>
    public JsonObject? Selection { get; }

    public int Step => _messages.Skip(_start + 1).Count(message => IsFrom(message, "assistant"));

    public bool Contains(string text) => _messages.Any(message => message.ToJsonString().Contains(text, StringComparison.Ordinal));

    /// <summary>Puts what this assignment asks for into a rehearsed answer.</summary>
    public JsonObject Complete(JsonObject answer) => JsonNode.Parse(answer.ToJsonString()
        .Replace(Answers.Reference, RequestedReference.Match(_prompt).Groups[1].Value, StringComparison.Ordinal)
        .Replace(Answers.Range, RequestedRange.Match(_prompt).Groups[1].Value, StringComparison.Ordinal)) as JsonObject ?? [];

    private static bool IsFrom(JsonObject message, string role) => message["role"]?.ToString() == role;

    private static string TextOf(JsonObject message) => message["content"] is JsonArray blocks
        ? string.Join('\n', blocks.Select(block => block?["text"]?.ToString()))
        : message["content"]?.ToString() ?? "";

    [GeneratedRegex("every commit: `([^`]+)`")]
    private static partial Regex RequestedReference { get; }

    [GeneratedRegex("`git diff ([^`]+)`")]
    private static partial Regex RequestedRange { get; }
}
