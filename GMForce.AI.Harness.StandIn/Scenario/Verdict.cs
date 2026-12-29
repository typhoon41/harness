using GMForce.AI.Harness.StandIn.Boards;
using GMForce.AI.Harness.StandIn.Claude;
using GMForce.AI.Harness.StandIn.GitHub;

namespace GMForce.AI.Harness.StandIn.Scenario;

/// <summary>Compares what the harness has done so far with what the scenario expects at its end.</summary>
internal sealed class Verdict(Board board, Conversations conversations, RemoteRepository repository, PublicationVerdict publication)
{
    private const string FailureComment = "The implementation stopped.";

    public object Read()
    {
        string[] open = [.. Untouched(), .. SentBack(), .. Rehearsal.Publishable.SelectMany(publication.Read), .. Refused(), .. Overall()];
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
            || !comment.Text.Contains(Rehearsal.MissingQuestion, StringComparison.Ordinal))
        {
            yield return $"'{Rehearsal.Vague.Title}' must lose only its flag and get one comment with the question.";
        }

        if (conversations.WasAsked(Rehearsal.Vague))
        {
            yield return $"'{Rehearsal.Vague.Title}' must not be implemented.";
        }
    }

    private IEnumerable<string> Refused()
    {
        if (board.Find(Rehearsal.Trespassing.Id) is not { Comments: [var comment] } || !comment.Text.Contains(FailureComment, StringComparison.Ordinal))
        {
            yield return $"'{Rehearsal.Trespassing.Title}' must fail with one comment.";
        }

        if (repository.Branches().Length > Rehearsal.Publishable.Sum(rehearsal => rehearsal.PullRequests) + 1)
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

        foreach (var rehearsal in Rehearsal.All.Where(rehearsal => rehearsal.Interruption is not null && !conversations.WasInterrupted(rehearsal)))
        {
            yield return $"The allowance must run out in the work on '{rehearsal.Title}'.";
        }

        if (!conversations.WasGated)
        {
            yield return "The toolkit's skill gate must refuse an edit without skills.";
        }

        if (!conversations.FollowedChoices)
        {
            yield return "Every ticket must be implemented and reviewed by the agents its estimate chose.";
        }
    }
}
