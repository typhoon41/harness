namespace GMForce.AI.Harness.StandIn.Scenario;

/// <summary>
/// The person the harness asks. Every comment has their account, because the harness writes with it too. They answer each question
/// twice, and forget the prefix at first.
/// </summary>
internal static class Owner
{
    public const string Account = "the-owner";
    public const string Wish = "Say it louder.";

    /// <summary>The end of every message about a question.</summary>
    public const string Reminder = "Start your answer with one of these";

    private const string QuestionMarker = "No agent goes on with it before";
    private static readonly TimeSpan UntilUselessAnswer = TimeSpan.FromSeconds(1);
    private static readonly TimeSpan UntilAnswer = TimeSpan.FromSeconds(8);

    /// <summary>What can be read by now: the comments of the harness and the owner's answers to them.</summary>
    public static PlayedComment[] Page(IReadOnlyList<PlayedComment> written, DateTimeOffset now) =>
    [
        .. written.Concat(written.Where(IsQuestion).SelectMany(AnswersTo)).Where(comment => comment.Time <= now).OrderBy(comment => comment.Time)
    ];

    private static bool IsQuestion(PlayedComment comment) => comment.Text.Contains(QuestionMarker, StringComparison.Ordinal);

    private static IEnumerable<PlayedComment> AnswersTo(PlayedComment question) =>
    [
        new PlayedComment(question.Time + UntilUselessAnswer, "Let me look at it."),
        new PlayedComment(question.Time + UntilAnswer, $"/request-changes {Wish}")
    ];
}
