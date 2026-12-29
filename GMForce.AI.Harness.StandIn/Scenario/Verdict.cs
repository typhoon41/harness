using GMForce.AI.Harness.StandIn.Boards;
using GMForce.AI.Harness.StandIn.Claude;
using GMForce.AI.Harness.StandIn.GitHub;

namespace GMForce.AI.Harness.StandIn.Scenario;

/// <summary>Compares what the harness has done so far with what the scenario expects at its end.</summary>
internal sealed class Verdict(Board board, PullRequests pullRequests, Conversations conversations, RemoteRepository repository)
{
    private const string FailureComment = "The implementation stopped.";

    public object Read()
    {
        string[] open = [.. Untouched(), .. SentBack(), .. Rehearsal.Publishable.SelectMany(Published), .. Refused(), .. Overall()];
        return new { passed = open.Length == 0, open };
    }

    private IEnumerable<string> Untouched()
    {
        foreach (var rehearsal in new[] { Rehearsal.Unflagged, Rehearsal.SimilarTag })
        {
            if (board.Find(rehearsal.Id) is not { Revision: 1 } || conversations.WasAsked(rehearsal))
            {
                yield return $"'{rehearsal.Title}' must not be touched.";
            }
        }
    }

    private IEnumerable<string> SentBack()
    {
        if (board.Find(Rehearsal.Vague.Id) is not { Tags: Rehearsal.OtherTag, Comments: [var comment] }
            || !comment.Contains(Rehearsal.MissingQuestion, StringComparison.Ordinal))
        {
            yield return $"'{Rehearsal.Vague.Title}' must lose only its flag and get one comment with the question.";
        }
        if (conversations.WasAsked(Rehearsal.Vague))
        {
            yield return $"'{Rehearsal.Vague.Title}' must not be implemented.";
        }
    }

    private IEnumerable<string> Published(Rehearsal rehearsal)
    {
        var prefix = $"agent/{board.NameOf(rehearsal)}-";
        var reference = board.ReferenceTo(rehearsal);
        var opened = pullRequests.Opened.Where(candidate => candidate.Head.StartsWith(prefix, StringComparison.Ordinal)).ToArray();
        if (opened is not [{ Draft: false } pullRequest] || !pullRequest.Body.StartsWith($"{reference}\n", StringComparison.Ordinal))
        {
            yield return $"'{rehearsal.Title}' needs exactly one pull request that mentions the ticket.";
            yield break;
        }
        if (repository.Commits(pullRequest.Head) is not [var commit, ..] || !commit.Contains($"|{reference}", StringComparison.Ordinal))
        {
            yield return $"'{rehearsal.Title}' needs a pushed branch with a commit that mentions the ticket.";
        }
        if (board.Find(rehearsal.Id) is not { Comments: [var comment] } || !comment.Contains(pullRequest.Url, StringComparison.Ordinal))
        {
            yield return $"'{rehearsal.Title}' needs one comment with the pull request.";
        }
    }

    private IEnumerable<string> Refused()
    {
        if (board.Find(Rehearsal.Trespassing.Id) is not { Comments: [var comment] } || !comment.Contains(FailureComment, StringComparison.Ordinal))
        {
            yield return $"'{Rehearsal.Trespassing.Title}' must fail with one comment.";
        }
        if (repository.Branches().Length > Rehearsal.Publishable.Count + 1)
        {
            yield return "A branch was pushed that must not exist.";
        }
    }

    private IEnumerable<string> Overall()
    {
        if (!conversations.Overlapped())
        {
            yield return "Two tickets must be implemented at the same time.";
        }
        if (!conversations.WasLimited)
        {
            yield return "The allowance must run out once.";
        }
        if (!conversations.WasGated(Rehearsal.First))
        {
            yield return "The toolkit's skill gate must refuse an edit without skills.";
        }
        if (!conversations.FollowedChoice)
        {
            yield return "Every ticket must be implemented by the agent its estimate chose.";
        }
    }
}
