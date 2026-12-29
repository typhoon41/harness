namespace GMForce.AI.Harness.Services.Notices;

/// <summary>
/// Makes a text of an agent safe for a page people read. It can neither call anybody by name, which would send mails to strangers,
/// nor open an HTML tag or comment, which would hide what follows. The added character has no width, so nobody sees it.
/// </summary>
public static class PageText
{
    /// <summary>GitHub refuses a comment or description with more than 65536 characters.</summary>
    public const int Longest = 50_000;

    private const char Divider = '\u200B';

    public static string Of(string text, int longest = Longest)
    {
        ArgumentNullException.ThrowIfNull(text);
        var safe = text.Replace("@", $"@{Divider}", StringComparison.Ordinal).Replace("<", $"<{Divider}", StringComparison.Ordinal);
        return safe.Length <= longest ? safe : $"{safe[..longest]}\n\n(Shortened. The review log has the whole text.)";
    }
}
