using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Services.Runs.Reviews;

namespace GMForce.AI.Harness.Services.Notices;

/// <summary>
/// Shows in the pull request's description what the agents said to each other, because changing it sends nobody a mail.
/// The text is made from the stored run at the last moment, so a late delivery is never outdated.
/// </summary>
public class DescriptionChannel(ITicketRunRetrievalRepository runs, IPullRequests pullRequests, ReviewText texts) : INoticeChannel
{
    public const string ChannelName = "Description";

    public string Name => ChannelName;

    public async Task Deliver(Notice notice, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(notice);
        if (await runs.Find(notice.RunId, cancellationToken) is { State: { PullRequestUrl: { } address, PullRequest: { } draft } state })
        {
            await pullRequests.Describe(address, draft.Title, texts.Description(state, draft), cancellationToken);
        }
    }
}
