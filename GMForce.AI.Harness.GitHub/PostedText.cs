using System.Text.Json;
using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.GitHub;

/// <summary>Something written on a pull request, wherever GitHub keeps it.</summary>
public record PostedText(DateTimeOffset Time, string Account, string Content)
{
    // People who use GitHub's own review buttons answer without typing a prefix.
    private static readonly Dictionary<string, string> Verdicts = new(StringComparer.OrdinalIgnoreCase)
    {
        ["APPROVED"] = AnswerPrefix.Approve,
        ["CHANGES_REQUESTED"] = AnswerPrefix.RequestChanges
    };

    public static PostedText OfComment(JsonElement comment) => new(TimeOf(comment, "created_at"), AccountOf(comment), TextOf(comment, "body"));

    public static PostedText OfReview(JsonElement review)
    {
        var body = TextOf(review, "body");
        var content = Verdicts.TryGetValue(TextOf(review, "state"), out var prefix) && !AnswerPrefix.IsIn(body)
            ? $"{prefix} {body}".Trim()
            : body;
        return new PostedText(TimeOf(review, "submitted_at"), AccountOf(review), content);
    }

    /// <summary>A line that a later commit has replaced has only its original number.</summary>
    public static PostedText OfLine(JsonElement comment)
    {
        var line = TextOf(comment, "line") is { Length: > 0 } current ? current : TextOf(comment, "original_line");
        return new PostedText(TimeOf(comment, "created_at"), AccountOf(comment), $"`{TextOf(comment, "path")}:{line}`: {TextOf(comment, "body")}");
    }

    /// <summary>A review that is not submitted yet has no time and is no answer.</summary>
    private static DateTimeOffset TimeOf(JsonElement element, string name) =>
        element.TryGetProperty(name, out var time) && time.ValueKind == JsonValueKind.String ? time.GetDateTimeOffset() : DateTimeOffset.MinValue;

    private static string AccountOf(JsonElement element) =>
        element.TryGetProperty("user", out var user) && user.ValueKind == JsonValueKind.Object ? TextOf(user, "login") : "";

    private static string TextOf(JsonElement element, string name) =>
        element.TryGetProperty(name, out var value) && value.ValueKind != JsonValueKind.Null ? value.ToString().Trim() : "";
}
