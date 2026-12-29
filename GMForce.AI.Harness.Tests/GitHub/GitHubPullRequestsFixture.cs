using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Tests.Host;

namespace GMForce.AI.Harness.Tests.GitHub;

internal sealed class GitHubPullRequestsFixture
{
    private const string Search = "pulls?state=open&head=owner%3Aagent%2F7";

    private static CancellationToken Cancellation => TestContext.CurrentContext.CancellationToken;

    [Test]
    public async Task OpenNewPullRequest()
    {
        using var github = new FakedGitHub();
        github.Put(Search);
        github.PutOne("POST pulls", new { html_url = FakedGitHub.PullRequest });

        var address = await github.PullRequests().Open("agent/7", "feat: add a button", "AB#7", Cancellation);

        (address, github.Changes.Single()).ShouldEqual((FakedGitHub.PullRequest,
            """POST pulls {"title":"feat: add a button","body":"AB#7","head":"agent/7","base":"main","draft":false}"""));
    }

    [Test]
    public async Task KeepOpenPullRequest()
    {
        using var github = new FakedGitHub();
        github.Put(Search, new { html_url = FakedGitHub.PullRequest });

        var address = await github.PullRequests().Open("agent/7", "feat: add a button", "AB#7", Cancellation);

        (address, github.Changes.Length).ShouldEqual((FakedGitHub.PullRequest, 0));
    }

    [Test]
    public async Task ReplaceDescription()
    {
        using var github = new FakedGitHub();

        await github.PullRequests().Describe(FakedGitHub.PullRequest, "feat: add a button", "AB#7", Cancellation);

        github.Changes.ShouldEqual(["""PATCH pulls/7 {"title":"feat: add a button","body":"AB#7"}"""]);
    }

    [Test]
    public async Task SignPostedComment()
    {
        using var github = new FakedGitHub();

        await github.PullRequests().Comment(FakedGitHub.PullRequest, "first", "What now?\n", Cancellation);

        github.Changes.ShouldEqual(["""POST issues/7/comments {"body":"What now?\n\n\u003C!-- harness:first --\u003E"}"""]);
    }

    /// <remarks>The second page holds the comment, so this also proves that every page is read.</remarks>
    [Test]
    public async Task PostCommentOnlyOnce()
    {
        using var github = new FakedGitHub();
        github.Put("issues/7/comments?per_page=100&page=1", [.. Enumerable.Repeat(Posted.Comment(1, "Hello."), 100)]);
        github.Put("issues/7/comments?per_page=100&page=2", Posted.Question(2, "first"));

        await github.PullRequests().Comment(FakedGitHub.PullRequest, "first", "What now?", Cancellation);

        Assert.That(github.Changes, Is.Empty);
    }

    [Test]
    public async Task ReadEverythingPeopleWrote()
    {
        using var github = new FakedGitHub();
        github.Put("issues/7/comments", Posted.Comment(1, "/approve too early"), Posted.Question(2, "first"),
            Posted.Comment(6, "> What now?\n> <!-- harness:first -->\n\nLet me think.", "somebody"), Posted.Question(7, "second"));
        github.Put("pulls/7/reviews", Posted.Review(1, "APPROVED", ""), Posted.Review(3, "COMMENTED", ""), Posted.Review(5, "APPROVED", "Nice."),
            Posted.Review(8, "CHANGES_REQUESTED", "/request-changes Use red."), Posted.UnfinishedReview("/approve"));
        github.Put("pulls/7/comments", Posted.LineComment(4, "Why?"));

        var remarks = await github.PullRequests().RemarksAfter(FakedGitHub.PullRequest, "first", Cancellation);

        remarks.ToArray().ShouldEqual(
        [
            new Remark("the-owner", "`src/button.ts:3`: Why?"),
            new Remark("the-owner", "/approve Nice."),
            new Remark("somebody", "> What now?\n> <!-- harness:first -->\n\nLet me think."),
            new Remark("the-owner", "/request-changes Use red.")
        ]);
    }

    /// <remarks>A mail program puts the question below the answer, and somebody who copies the text brings its last line along.</remarks>
    [Test]
    public async Task ReadAnswerAboveQuestion()
    {
        using var github = new FakedGitHub();
        github.Put("issues/7/comments", Posted.Question(2, "first"), Posted.Comment(3, "Why?\n\n> What now?\n>\n> <!-- harness:first -->"),
            Posted.Comment(4, "/approve\n\nWhat now?\n\n<!-- harness:first -->"));
        github.Put("pulls/7/reviews");
        github.Put("pulls/7/comments");

        var remarks = await github.PullRequests().RemarksAfter(FakedGitHub.PullRequest, "first", Cancellation);

        remarks.Select(remark => remark.Text.Split('\n')[0]).ToArray().ShouldEqual(["Why?", "/approve"]);
    }

    /// <remarks>The question is posted later, so nothing that is already there can be an answer to it.</remarks>
    [Test]
    public async Task ReadNothingBeforeQuestion()
    {
        using var github = new FakedGitHub();
        github.Put("issues/7/comments", Posted.Comment(1, "/approve"));

        var remarks = await github.PullRequests().RemarksAfter(FakedGitHub.PullRequest, "first", Cancellation);

        Assert.That(remarks, Is.Empty);
    }

    [Test]
    public async Task ReportRefusal()
    {
        using var github = new FakedGitHub();
        var unknown = new Uri("https://github.com/owner/project/pull/8");

        var read = () => (Task)github.PullRequests().RemarksAfter(unknown, "first", Cancellation);

        await read.ShouldThrow<HttpRequestException>();
    }
}
