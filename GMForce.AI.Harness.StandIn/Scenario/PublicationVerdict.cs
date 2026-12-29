using GMForce.AI.Harness.StandIn.Boards;
using GMForce.AI.Harness.StandIn.Claude;
using GMForce.AI.Harness.StandIn.GitHub;

namespace GMForce.AI.Harness.StandIn.Scenario;

/// <summary>Checks a ticket whose change has to be reviewed and delivered.</summary>
internal sealed class PublicationVerdict(
    Board board,
    PullRequests pullRequests,
    Conversations conversations,
    RemoteRepository repository,
    DeliveryVerdict delivery)
{
    public IEnumerable<string> Read(Rehearsal rehearsal)
    {
        var prefix = $"agent/{board.NameOf(rehearsal)}-";
        var reference = board.ReferenceTo(rehearsal);
        PlayedPullRequest[] opened =
        [
            .. pullRequests.Opened.Where(candidate => candidate.Head.StartsWith(prefix, StringComparison.Ordinal)).OrderBy(candidate => candidate.Number)
        ];
        return opened.Length == rehearsal.PullRequests && opened.All(pullRequest => IsPresentable(pullRequest, reference))
            ?
            [
                .. opened.SelectMany(pullRequest => Commits(rehearsal, pullRequest, reference)),
                .. Review(rehearsal, opened[0]),
                .. delivery.Read(rehearsal, opened)
            ]
            : [$"'{rehearsal.Title}' needs exactly {rehearsal.PullRequests} pull requests that mention the ticket."];
    }

    private static bool IsPresentable(PlayedPullRequest pullRequest, string reference) =>
        !pullRequest.Draft && pullRequest.Body.StartsWith($"{reference}\n", StringComparison.Ordinal);

    private IEnumerable<string> Commits(Rehearsal rehearsal, PlayedPullRequest pullRequest, string reference)
    {
        var commits = repository.Commits(pullRequest.Head);
        if (commits is not [var latest, ..] || !latest.Contains($"|{reference}", StringComparison.Ordinal))
        {
            yield return $"'{rehearsal.Title}' needs a pushed branch with a commit that mentions the ticket.";
        }

        if (commits.Any(commit => commit.Contains(Work.ForbiddenCommit, StringComparison.Ordinal)))
        {
            yield return $"'{rehearsal.Title}' must not be changed by its reviewer.";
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
