using GMForce.AI.Harness.Domain.Conditions;

namespace GMForce.AI.Harness.Domain.Models;

/// <content>What becomes of the change after the agents have accepted it.</content>
public partial class TicketRun
{
    /// <summary>True until the run works on something new, which gets a pull request of its own.</summary>
    public bool IsMerged => State.Merged.Any(change => change.PullRequest == State.PullRequestUrl);

    /// <summary>The commit that brought the latest change into the base branch. Null while it is not merged.</summary>
    public string? MergeCommit => IsMerged ? State.Merged[^1].Commit : null;

    /// <summary>The run stays in its stage, which looks again after a while.</summary>
    /// <param name="what">What is missing, as the end of a sentence.</param>
    public void Await(string what, DateTimeOffset now) =>
        Change(State with { Condition = new WaitingForCheck(), Wait = new Wait(what, State.Wait?.Since ?? now) });

    /// <param name="commit">The commit in the base branch.</param>
    public void Merge(string commit)
    {
        if (State.PullRequestUrl is { } address && !IsMerged)
        {
            Change(State with { Merged = [.. State.Merged, new MergedChange(address, State.Branch, commit)] });
        }
    }

    /// <summary>Goes on with a new branch, because nobody would ever merge more commits on the old one.</summary>
    public void Reopen() => Change(State with
    {
        Branch = $"{State.Merged[0].Branch}-{State.Merged.Count + 1}",
        SessionId = null,
        SessionAgent = null,
        EarlierCost = Cost,
        SessionCost = 0,
        PullRequest = null,
        PullRequestUrl = null,
        CheckedCommit = null,
        PublishedCommit = null,
        ReviewedCommit = null,
        Reviews = ReviewHistory.None
    });

    /// <summary>The next reviewers see the whole change, because the new commits contain other people's work as well.</summary>
    public void ForgetReviewedCommit() => Change(State with { ReviewedCommit = null });

    public void FailTest() => Change(State with { FailedTests = State.FailedTests + 1 });
}
