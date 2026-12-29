using GMForce.AI.Harness.StandIn.Boards;
using GMForce.AI.Harness.StandIn.Claude;
using GMForce.AI.Harness.StandIn.GitHub;

namespace GMForce.AI.Harness.StandIn.Scenario;

/// <summary>Checks that a change was merged and tested, and that people heard only what they have to know.</summary>
internal sealed class DeliveryVerdict(Board board, Conversations conversations)
{
    private const string Ending = "ready for production";

    /// <param name="opened">All pull requests of the ticket, oldest first.</param>
    public IEnumerable<string> Read(Rehearsal rehearsal, IReadOnlyList<PlayedPullRequest> opened)
    {
        if (opened.Any(pullRequest => pullRequest.MergeCommit is null))
        {
            yield return $"Every pull request of '{rehearsal.Title}' must be merged.";
        }

        if (!conversations.WasTested(rehearsal))
        {
            yield return $"An agent must try '{rehearsal.Title}' on the test environment.";
        }

        // One comment per merge and one at the end.
        PlayedComment[] onTicket = [.. board.Find(rehearsal.Id)?.Comments ?? []];
        if (!IsComplete(onTicket, rehearsal.TicketQuestions, rehearsal.TicketQuestions + opened.Count + 1)
            || !opened.All(pullRequest => onTicket.Any(comment => comment.Text.Contains(pullRequest.Url, StringComparison.Ordinal))))
        {
            yield return $"The ticket '{rehearsal.Title}' needs a comment per question, per merge and at the end.";
        }

        // Each of them sends mails, so agents that settle something alone must not add any.
        PlayedComment[] onPullRequests = [.. opened.SelectMany(pullRequest => pullRequest.Comments)];
        if (!IsComplete(onPullRequests, rehearsal.PullRequestQuestions, rehearsal.PullRequestQuestions + 1))
        {
            yield return $"The pull request of '{rehearsal.Title}' needs a comment per question and one at the end.";
        }
    }

    /// <summary>A question counts only when it says how to answer.</summary>
    private static bool IsComplete(PlayedComment[] comments, int questions, int all) =>
        comments.Length == all
        && comments.Count(comment => comment.Text.Contains(Owner.Reminder, StringComparison.Ordinal)) == questions
        && comments[^1].Text.Contains(Ending, StringComparison.Ordinal);
}
