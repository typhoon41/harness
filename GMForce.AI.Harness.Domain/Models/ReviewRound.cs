namespace GMForce.AI.Harness.Domain.Models;

/// <summary>What every reviewer said about one version of the change, and what came of it.</summary>
/// <param name="Number">The run's round in which the reviewers were asked.</param>
/// <param name="Commit">The commit they judged.</param>
public record ReviewRound(int Number, string Commit, IReadOnlyList<AgentReview> Reviews)
{
    /// <summary>What a person decided about this round. Null when nobody was needed.</summary>
    public PersonAnswer? Answer { get; init; }

    /// <summary>What the coding agent did about the findings. Null until it is finished.</summary>
    public string? Reply { get; init; }

    public bool IsBlocking() => Reviews.Any(review => review.Report.IsBlocking());

    /// <summary>A person has the last word, whatever the reviewers said.</summary>
    public string Verdict() => Answer is { } answer ? $"{answer.Person} {answer.Decision}" : VerdictOfReviewers();

    private string VerdictOfReviewers()
    {
        if (Reviews.Any(review => review.Report.NeedsHuman()))
        {
            return "a person must decide";
        }

        return IsBlocking() ? "changes wanted" : "accepted";
    }
}
