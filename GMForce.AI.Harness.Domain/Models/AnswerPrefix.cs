namespace GMForce.AI.Harness.Domain.Models;

/// <summary>The word an answer to the harness has to start with. Everything else is a normal comment.</summary>
public static class AnswerPrefix
{
    public const string Approve = "/approve";
    public const string RequestChanges = "/request-changes";

    private static readonly string[] All = [Approve, RequestChanges];

    /// <summary>True for an answer of any kind.</summary>
    public static bool IsIn(string text) => All.Any(prefix => IsIn(text, prefix));

    /// <remarks>"/approved" or "/approve-later" is a word of its own.</remarks>
    public static bool IsIn(string text, string prefix)
    {
        ArgumentNullException.ThrowIfNull(text);
        ArgumentNullException.ThrowIfNull(prefix);
        var start = text.TrimStart();
        return start.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)
            && (start.Length == prefix.Length || !(char.IsLetterOrDigit(start[prefix.Length]) || start[prefix.Length] == '-'));
    }

    /// <summary>Returns the text without its prefix, if it has one.</summary>
    public static string Remove(string text) => All.FirstOrDefault(prefix => IsIn(text, prefix)) is { } found
        ? text.TrimStart()[found.Length..].TrimStart(' ', ':', ',', '.').Trim()
        : text.Trim();
}
