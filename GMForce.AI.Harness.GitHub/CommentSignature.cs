using System.Text.RegularExpressions;
using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.GitHub;

/// <summary>
/// The invisible last line of every comment the harness writes. It is needed because the harness and its owner use the same
/// account. A person can quote a whole comment and is still recognised, because only a last line of its own counts, and never below
/// an answer.
/// </summary>
public partial class CommentSignature(string key)
{
    private readonly string _line = $"<!-- harness:{key} -->";

    public string PutUnder(string markdown) => $"{markdown.TrimEnd()}\n\n{_line}";

    public bool IsUnder(PostedText comment) => comment.Content.EndsWith(_line, StringComparison.Ordinal);

    public static bool IsFromPerson(PostedText comment) => AnswerPrefix.IsIn(comment.Content) || !AnySignature.IsMatch(comment.Content);

    [GeneratedRegex(@"^<!-- harness:\w+ -->\z", RegexOptions.Multiline)]
    private static partial Regex AnySignature { get; }
}
