using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Tests.Host;

namespace GMForce.AI.Harness.Tests.Jira;

internal sealed class JiraTicketSourceFixture
{
    /// <remarks>Jira sorts the tickets: the most urgent first, then the oldest.</remarks>
    private const string Search =
        "search/jql?jql=project%20%3D%20%22PROJ%22%20AND%20labels%20%3D%20%22Agent-Ready%22%20ORDER%20BY%20priority%20DESC%2C%20created%20ASC";

    private static CancellationToken Cancellation => TestContext.CurrentContext.CancellationToken;

    [Test]
    public async Task FollowEveryPageOfTheSearch()
    {
        using var jira = new FakedJira();
        jira.Put(Search, new { issues = new[] { new { key = "PROJ-6" } }, nextPageToken = "more" });
        jira.Put($"{Search}&fields=summary&maxResults=100&nextPageToken=more", new { issues = new[] { new { key = "PROJ-7" } } });
        jira.Put("issue/PROJ-7?", Issues.Labelled("Agent-Ready"));

        var tickets = await jira.Tickets().Flagged(Cancellation);

        tickets.Select(ticket => ticket.Identity.Id).ToArray().ShouldEqual(["PROJ-7"]);
    }

    /// <remarks>The search can still find an issue that has just lost its label.</remarks>
    [Test]
    public async Task LeaveOutUnlabelledTicket()
    {
        using var jira = new FakedJira();
        jira.Put(Search, new { issues = new[] { new { key = "PROJ-7" } } });
        jira.Put("issue/PROJ-7?", Issues.Labelled("web"));

        var tickets = await jira.Tickets().Flagged(Cancellation);

        Assert.That(tickets, Is.Empty);
    }

    /// <remarks>Jira answers a search with a wrong token like one by an anonymous visitor: successfully, without tickets.</remarks>
    [Test]
    public async Task ReportRefusedTokenOnSearch()
    {
        using var jira = new FakedJira();
        jira.RefuseToken();
        jira.Put(Search, new { issues = Array.Empty<object>() });

        var search = () => (Task)jira.Tickets().Flagged(Cancellation);

        await search.ShouldThrow<InvalidOperationException>();
    }

    /// <remarks>Taking the ticket for deleted would cancel the work on it.</remarks>
    [Test]
    public async Task ReportRefusedTokenOnMissingTicket()
    {
        using var jira = new FakedJira();
        jira.RefuseToken();

        var find = () => (Task)jira.Tickets().Find("PROJ-7", Cancellation);

        await find.ShouldThrow<InvalidOperationException>();
    }

    [Test]
    public async Task FindNothingForDeletedTicket()
    {
        using var jira = new FakedJira();

        var ticket = await jira.Tickets().Find("PROJ-8", Cancellation);

        Assert.That(ticket, Is.Null);
    }

    [Test]
    public async Task RemoveOnlyTheReadyLabel()
    {
        using var jira = new FakedJira();
        jira.Put("issue/PROJ-7?", Issues.Labelled("web", "agent-ready"));

        await jira.Tickets().RemoveFlag("PROJ-7", Cancellation);

        jira.Changes.ShouldEqual(["""PUT issue/PROJ-7 {"update":{"labels":[{"remove":"agent-ready"}]}}"""]);
    }

    [Test]
    public async Task SignPostedComment()
    {
        using var jira = new FakedJira();

        await jira.Tickets().Comment("PROJ-7", "run-1", "Done.", Cancellation);

        jira.Changes.ShouldEqual(
        [
            """POST issue/PROJ-7/comment {"body":{"version":1,"type":"doc","content":[{"type":"paragraph","content":[{"type":"text","text":"Done."}]},{"type":"paragraph","content":[{"type":"text","text":"harness:run-1"}]}]}}"""
        ]);
    }

    /// <remarks>The second page holds the comment, so this also proves that every page is read.</remarks>
    [Test]
    public async Task PostCommentOnlyOnce()
    {
        using var jira = new FakedJira();
        jira.Put("issue/PROJ-7/comment?startAt=0", new { total = 2, comments = new[] { new { renderedBody = "<p>Hello</p>" } } });
        jira.Put("issue/PROJ-7/comment?startAt=1", new { total = 2, comments = new[] { new { renderedBody = "<p>Done.</p><p>harness:run-1</p>" } } });

        await jira.Tickets().Comment("PROJ-7", "run-1", "Done.", Cancellation);

        Assert.That(jira.Changes, Is.Empty);
    }

    [Test]
    public async Task ReadAnswerWithAccount()
    {
        using var jira = new FakedJira();
        var owner = new { displayName = "Ana", accountId = "5b10" };
        jira.Put("issue/PROJ-7/comment", new
        {
            total = 2,
            comments = new[]
            {
                new { renderedBody = "<p>What now?</p><p>harness:run-1</p>", author = owner },
                new { renderedBody = "<p>/approve</p>", author = owner }
            }
        });

        var remarks = await jira.Tickets().RemarksAfter("PROJ-7", "run-1", Cancellation);

        remarks.ToArray().ShouldEqual([new Remark("5b10", "/approve")]);
    }
}
