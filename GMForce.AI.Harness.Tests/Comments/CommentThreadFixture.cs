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
        new TicketComment("Ana", "ana", "<p>Which size?</p><p><small>harness:first</small></p>"),
        new TicketComment("Ana", "ana", "<p>/request-changes Make it big.</p>"),
        new TicketComment("Ana", "ana", "<p>What now?</p><p><small>harness:question1</small></p>"),
        new TicketComment("Ben", "ben", "<div>/approve</div><blockquote>What now? harness:question1</blockquote>"),
        new TicketComment("Ana", "ana", "<p>Done.</p><p><small>harness:second</small></p>"),
        new TicketComment("Ben", "ben", "<p>Thanks.</p>")
    ]);

    /// <remarks>Without a question, a comment that begins like an answer is one more wish. Nobody would hear of it otherwise.</remarks>
    [Test]
    public void KeepQuestionsAndAnswersOutOfTicket()
    {
        var sections = Thread.Sections().ToArray();

        sections.ShouldEqual(
        [
            new TicketSection("Comment by Ana", "Use blue."),
            new TicketSection("Comment by Ana", "/request-changes Make it big."),
            new TicketSection("Comment by Ben", "Thanks.")
        ]);
    }

    [Test]
    public void ReadOnlyPeopleAfterQuestion()
    {
        var remarks = Thread.RemarksAfter("question1");

        remarks.Select(remark => $"{remark.Account}: {remark.Text.Split('\n')[0]}").ToArray().ShouldEqual(["ben: /approve", "ben: Thanks."]);
    }
}
