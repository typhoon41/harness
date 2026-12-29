using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using GMForce.AI.Harness.StandIn.Scenario;

namespace GMForce.AI.Harness.StandIn.Claude;

/// <summary>A request to Claude's messages API, read for the assignment it belongs to and how far that one has come.</summary>
internal sealed partial class MessageRequest
{
    private const string TicketMarker = "<ticket>";
    private const string RepairMarker = "cannot be published yet";
    private const string EstimationMarker ="You decide whether a ticket";
    private readonly JsonObject[] _messages;
    private readonly int _assignment;

    public MessageRequest(JsonNode body)
    {
        Model = body["model"]?.ToString() ?? "";
        _messages = [.. body["messages"]?.AsArray().OfType<JsonObject>() ?? []];
        _assignment = Array.FindLastIndex(_messages, message => IsFrom(message, "user") && TextOf(message).Contains(TicketMarker, StringComparison.Ordinal));
        var text = _assignment < 0 ? "" : TextOf(_messages[_assignment]);
        Rehearsal = body["tools"] is null ? null : Rehearsal.All.FirstOrDefault(rehearsal => text.Contains($"# {rehearsal.Title}\n", StringComparison.Ordinal));
        IsEstimation = text.Contains(EstimationMarker, StringComparison.Ordinal);
        IsRepair = text.Contains(RepairMarker, StringComparison.Ordinal);
        Reference = RequestedReference.Match(text).Groups[1].Value;
    }

    /// <summary>What the assignment wants every commit to mention.</summary>
    public string Reference { get; }

    public string Model { get; }

    public Rehearsal? Rehearsal { get; }

    public bool IsEstimation { get; }

    public bool IsRepair { get; }

    public int Step => _messages.Skip(_assignment + 1).Count(message => IsFrom(message, "assistant"));

    public bool Contains(string text) => _messages.Any(message => message.ToJsonString().Contains(text, StringComparison.Ordinal));

    private static bool IsFrom(JsonObject message, string role) => message["role"]?.ToString() == role;

    private static string TextOf(JsonObject message) => message["content"] is JsonArray blocks
        ? string.Join('\n', blocks.Select(block => block?["text"]?.ToString()))
        : message["content"]?.ToString() ?? "";

    [GeneratedRegex("every commit: `([^`]+)`")]
    private static partial Regex RequestedReference { get; }
}
