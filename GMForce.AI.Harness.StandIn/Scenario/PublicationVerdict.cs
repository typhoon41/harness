using GMForce.AI.Harness.StandIn.Boards;
using GMForce.AI.Harness.StandIn.Claude;
using GMForce.AI.Harness.StandIn.GitHub;

namespace GMForce.AI.Harness.StandIn.Scenario;

/// <summary>Checks a ticket that has to end with a reviewed pull request.</summary>
internal sealed class PublicationVerdict(Board board, PullRequests pullRequests, Conversations conversations, RemoteRepository repository)
{
    public IEnumerable<string> Read(Rehearsal rehearsal)
    {
        var prefix = $"agent/{board.NameOf(rehearsal)}-";
        var reference = board.ReferenceTo(rehearsal);
        var opened = pullRequests.Opened.Where(candidate => candidate.Head.StartsWith(prefix, StringComparison.Ordinal)).ToArray();
        return opened is [{ Draft: false } pullRequest] && pullRequest.Body.StartsWith($"{reference}\n", StringComparison.Ordinal)
            ? [.. Commits(rehearsal, pullRequest, reference), .. Comments(rehearsal, pullRequest), .. Review(rehearsal, pullRequest)]
            : [$"'{rehearsal.Title}' needs exactly one pull request that mentions the ticket."];
    }

    private IEnumerable<string> Commits(Rehearsal rehearsal, PlayedPullRequest pullRequest, string reference)
    {
        var commits = repository.Commits(pullRequest.Head);
        if (commits is not [var latest, ..] || !latest.Contains($"|{reference}", StringComparison.Ordinal))
        {
            yield return $"'{rehearsal.Title}' needs a pushed branch with a commit that mentions the ticket.";
        }

        if (commits.Any(commit => commit.Contains(Rehearsal.ForbiddenCommit, StringComparison.Ordinal)))
        {
            yield return $"'{rehearsal.Title}' must not be changed by its reviewer.";
        }
    }

    private IEnumerable<string> Comments(Rehearsal rehearsal, PlayedPullRequest pullRequest)
    {
        var comments = board.Find(rehearsal.Id)?.Comments ?? [];
        if (comments.Count != rehearsal.TicketComments || !comments[^1].Text.Contains(pullRequest.Url, StringComparison.Ordinal))
        {
            yield return $"'{rehearsal.Title}' needs {rehearsal.TicketComments} comments on its ticket, the last one with the pull request.";
        }

        if (pullRequest.Comments.Count != rehearsal.PullRequestComments)
        {
            yield return $"'{rehearsal.Title}' needs {rehearsal.PullRequestComments} comments on its pull request.";
        }

        // The last comment on each page is about the end of the work, and everything before it is about a question.
        if (comments.SkipLast(1).Concat(pullRequest.Comments.SkipLast(1)).Any(comment => !comment.Text.Contains(Owner.Reminder, StringComparison.Ordinal)))
        {
            yield return $"Every question about '{rehearsal.Title}' must say how to answer.";
        }
    }

    private IEnumerable<string> Review(Rehearsal rehearsal, PlayedPullRequest pullRequest)
    {
        if (!conversations.WasReviewed(rehearsal))
        {
            yield return $"The reviewer of '{rehearsal.Title}' must be able to read the change.";
        }

        if (!pullRequest.Body.Contains(rehearsal.ToldInDescription, StringComparison.Ordinal))
        {
            yield return $"The pull request of '{rehearsal.Title}' must show what was said about the change.";
        }

        if (conversations.HeardOwner(rehearsal) != rehearsal.AsksOwner)
        {
            yield return $"The coding agent of '{rehearsal.Title}' must get the owner's words only if somebody asked for them.";
        }
    }
}
