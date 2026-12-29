using System.Text.RegularExpressions;

namespace GMForce.AI.Harness.GitHub;

/// <summary>
/// The invisible last line of every comment the harness writes. It is needed because the harness and its owner use the same
/// account. Only the end counts, so a person can quote a whole comment and is still recognised.
/// </summary>
public partial class CommentSignature(string key)
{
    private readonly string _line = $"<!-- harness:{key} -->";

    public string PutUnder(string markdown) => $"{markdown.TrimEnd()}\n\n{_line}";

    public bool IsUnder(PostedText comment) => comment.Content.EndsWith(_line, StringComparison.Ordinal);

    public static bool IsUnderAny(PostedText comment) => AnySignature.IsMatch(comment.Content);

    [GeneratedRegex(@"<!-- harness:\w+ -->\z")]
    private static partial Regex AnySignature { get; }
}
