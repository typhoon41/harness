using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Infrastructure.Jira;
using GMForce.AI.Harness.Infrastructure.Tickets;
using GMForce.AI.Harness.Tests.Host;
using GMForce.AI.Harness.Tests.Jira.Sources;

namespace GMForce.AI.Harness.Tests.Jira;

internal sealed class IssueFixture
{
    [TestCaseSource(typeof(IssueSource), nameof(IssueSource.Cases))]
    public void ReadFlag(IssueData data)
    {
        var issue = new Issue(Issues.With(data.Labels, data.Status), Issues.Settings, Issues.Tickets);

        (issue.IsFlagged(), issue.ReadyLabels()).ShouldEqual((data.ExpectedFlagged, data.ExpectedLabels));
    }

    [Test]
    public void TurnIntoTicket()
    {
        var issue = new Issue(Issues.Labelled("Agent-Ready"), Issues.Settings, Issues.Tickets);

        var ticket = issue.ToTicket(new CommentThread([new TicketComment("Somebody", "somebody", "<p>Agreed.</p>")]));

        ticket.ShouldEqual(new Ticket(
            new TicketIdentity("PROJ-7", "PROJ-7", "Add a button", new Uri("https://jira.example/browse/PROJ-7")) { Tracker = "Jira" },
            true,
            [
                new TicketSection("Description", "Use blue."),
                new TicketSection("Acceptance Criteria", "It is blue."),
                new TicketSection("Risk", "Low"),
                new TicketSection("Comment by Somebody", "Agreed.")
            ])
        {
            Priority = "High"
        });
    }
}
