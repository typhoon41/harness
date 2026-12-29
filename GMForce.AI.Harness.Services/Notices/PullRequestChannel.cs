using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.Services.Notices;

/// <summary>Comments on the run's pull request. Every comment sends mails, so only what a person has to know goes this way.</summary>
public class PullRequestChannel(ITicketRunRetrievalRepository runs, IPullRequests pullRequests) : INoticeChannel
{
    public const string ChannelName = "PullRequest";

    public string Name => ChannelName;

    public async Task Deliver(Notice notice, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(notice);
        if (await runs.Find(notice.RunId, cancellationToken) is { State.PullRequestUrl: { } address })
        {
            await pullRequests.Comment(address, notice.Key, notice.Text, cancellationToken);
        }
    }
}
