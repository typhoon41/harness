namespace GMForce.AI.Harness.Tests.GitHub;

/// <summary>What people and the harness write on a pull request, as GitHub returns it. All of it was written at the same hour.</summary>
internal static class Posted
{
    public static object Comment(int minute, string body, string account = "the-owner") =>
        new { created_at = At(minute), body, user = new { login = account } };

    public static object Question(int minute, string key) => Comment(minute, $"What now?\n\n<!-- harness:{key} -->");

    public static object Review(int minute, string state, string body) =>
        new { submitted_at = At(minute), state, body, user = new { login = "the-owner" } };

    /// <summary>GitHub returns the reviews that are still being written to their author only, and the harness uses that account.</summary>
    public static object UnfinishedReview(string body) => new { state = "PENDING", body, user = new { login = "the-owner" } };

    public static object LineComment(int minute, string body) =>
        new { created_at = At(minute), path = "src/button.ts", line = (int?)null, original_line = 3, body, user = new { login = "the-owner" } };

    private static string At(int minute) => $"2030-01-01T12:{minute:00}:00Z";
}
