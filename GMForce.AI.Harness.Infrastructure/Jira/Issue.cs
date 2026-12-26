using System.Text.Json;
using GMForce.AI.Harness.Domain.Enumerations;
using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Infrastructure.Tickets;

namespace GMForce.AI.Harness.Infrastructure.Jira;

/// <summary>An issue as Jira returns it, with its long fields rendered as HTML and the names of its fields.</summary>
public class Issue(JsonElement content, JiraSettings settings, TicketSettings tickets)
{
    public string Key { get; } = content.GetProperty("key").ToString();

    /// <summary>The ready label as the issue spells it, because Jira removes a label only by its exact spelling.</summary>
    public IReadOnlyList<string> ReadyLabels() => [.. Labels().Where(tickets.IsReadyLabel)];

    public bool IsFlagged() => ReadyLabels().Count > 0 && !settings.IgnoredStates.Contains(TextOf("status"), StringComparer.OrdinalIgnoreCase);

    public Ticket ToTicket(IReadOnlyList<TicketComment> comments) => new(Identity(), IsFlagged(),
    [
        .. settings.TextFields.Select(field => new TicketSection(NameOf(field), LongTextOf(field))).Where(section => section.Text.Length > 0),
        .. comments.Select(comment => comment.ToSection())
    ]);

    private TicketIdentity Identity() => new(Key, settings.ReferencePattern.Replace("{id}", Key, StringComparison.Ordinal), TextOf("summary"),
        new Uri($"{settings.Url?.AbsoluteUri.TrimEnd('/')}/browse/{Key}"))
    {
        Tracker = Tracker.Jira
    };

    private string[] Labels() => Member("fields", "labels") is { ValueKind: JsonValueKind.Array } labels
        ? [.. labels.EnumerateArray().Select(label => label.ToString())]
        : [];

    private string NameOf(string field) => Member("names", field) is { ValueKind: JsonValueKind.String } name ? name.ToString() : field;

    /// <summary>Only fields with formatting are rendered. The others are read as they are.</summary>
    private string LongTextOf(string field) => Member("renderedFields", field) is { ValueKind: JsonValueKind.String } html
        ? PlainText.Of(html.ToString())
        : TextOf(field);

    /// <summary>A choice, such as a status or an option, is an object with its text in <c>name</c> or <c>value</c>.</summary>
    private string TextOf(string field) => Member("fields", field) switch
    {
        { ValueKind: JsonValueKind.String or JsonValueKind.Number } text => text.ToString(),
        { ValueKind: JsonValueKind.Object } choice when choice.TryGetProperty("name", out var name) => name.ToString(),
        { ValueKind: JsonValueKind.Object } choice when choice.TryGetProperty("value", out var value) => value.ToString(),
        _ => ""
    };

    private JsonElement? Member(string group, string name) =>
        content.TryGetProperty(group, out var members) && members.ValueKind == JsonValueKind.Object && members.TryGetProperty(name, out var value)
            ? value
            : null;
}
