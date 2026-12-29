using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Infrastructure.Tickets;
using GMForce.AI.Harness.Tests.Host;

namespace GMForce.AI.Harness.Tests.Comments;

/// <summary>Which comments on a ticket belong to its text, and which answer a question of the harness.</summary>
internal sealed class CommentThreadFixture
{
    private static CommentThread Thread => new(
    [
        new TicketComment("Ana", "ana", "<p>Use blue.</p>"),
        new TicketComment("Ana", "ana", "<p>/approve too early</p>"),
        new TicketComment("Ana", "ana", "<p>What now?</p><p><small>harness:first</small></p>"),
        new TicketComment("Ben", "ben", "<div>/approve</div><blockquote>What now? harness:first</blockquote>"),
        new TicketComment("Ana", "ana", "<p>Done.</p><p><small>harness:second</small></p>"),
        new TicketComment("Ben", "ben", "<p>Thanks.</p>")
    ]);

    [Test]
    public void KeepQuestionsAndAnswersOutOfTicket()
    {
        var sections = Thread.Sections().ToArray();

        sections.ShouldEqual([new TicketSection("Comment by Ana", "Use blue."), new TicketSection("Comment by Ben", "Thanks.")]);
    }

    [Test]
    public void ReadOnlyPeopleAfterQuestion()
    {
        var remarks = Thread.RemarksAfter("first");

        remarks.Select(remark => $"{remark.Account}: {remark.Text.Split('\n')[0]}").ToArray().ShouldEqual(["ben: /approve", "ben: Thanks."]);
    }
}
