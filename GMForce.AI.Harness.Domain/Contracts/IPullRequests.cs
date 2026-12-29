using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.Domain.Contracts;

public interface IPullRequests
{
    /// <summary>Opens a pull request for the branch, or returns the address of the one already open.</summary>
    Task<Uri> Open(string branch, string title, string body, CancellationToken cancellationToken);

    /// <summary>Replaces title and body. Unlike a comment, this sends nobody a mail.</summary>
    Task Describe(Uri pullRequest, string title, string body, CancellationToken cancellationToken);

    /// <param name="key">Identifies the comment, so repeating the call after a crash does not post it twice.</param>
    Task Comment(Uri pullRequest, string key, string markdown, CancellationToken cancellationToken);

    /// <summary>What people wrote after the comment with this key, oldest first. Empty while there is no such comment.</summary>
    Task<IReadOnlyList<Remark>> RemarksAfter(Uri pullRequest, string key, CancellationToken cancellationToken);

    Task<PullRequestStatus> Look(Uri pullRequest, CancellationToken cancellationToken);

    /// <summary>Returns the commit in the base branch. A refusal is an <see cref="HttpRequestException"/> with its reason.</summary>
    /// <param name="commit">What was reviewed. With any other commit on the branch, nothing is merged.</param>
    /// <param name="method">What the page calls the way to merge, such as <c>squash</c>.</param>
    Task<string> Merge(Uri pullRequest, string commit, string method, CancellationToken cancellationToken);
}
