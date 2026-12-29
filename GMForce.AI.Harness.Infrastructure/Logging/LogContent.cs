namespace GMForce.AI.Harness.Infrastructure.Logging;

/// <summary>Prepares what an agent wrote for the log: nothing is cut off, and the providers' secrets are hidden.</summary>
public class LogContent(params IEnumerable<string> secrets)
{
    private readonly string[] _secrets = [.. secrets.Where(secret => secret.Length > 0)];

    // The log store refuses entries over 2 MB. A character takes up to 3 bytes, and an entry holds the text twice: in its message and as a field.
    public const int LongestPart = 250_000;
    public const string Mask = "***";

    /// <summary>Also hides a secret that did not exist yet when the harness started.</summary>
    public LogContent Hiding(string secret) => new([.. _secrets, secret]);

    public IReadOnlyList<LogPart> Parts(string content)
    {
        var texts = Split(Hide(content)).ToArray();
        return [.. texts.Select((text, index) => new LogPart(index + 1, texts.Length, text))];
    }

    public string Hide(string content) =>
        _secrets.Aggregate(content, (text, secret) => text.Replace(secret, Mask, StringComparison.Ordinal));

    private static IEnumerable<string> Split(string content)
    {
        var start = 0;
        while (content.Length - start > LongestPart)
        {
            var length = char.IsHighSurrogate(content[start + LongestPart - 1]) ? LongestPart - 1 : LongestPart;
            yield return content.Substring(start, length);
            start += length;
        }
        yield return content[start..];
    }
}
