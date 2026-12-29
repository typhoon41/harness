using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.Infrastructure.Tickets;

/// <summary>Every comment on a ticket, oldest first, whoever wrote it.</summary>
public class CommentThread(IReadOnlyList<TicketComment> comments)
{
    public bool Has(string key) => comments.Any(comment => comment.Carries(key));

    /// <summary>
    /// The harness's own comments and the answers to its questions are left out of the ticket, so they never change its text.
    /// Otherwise an answer would make the run start over. Before the first question there is nothing to answer, so whatever people
    /// have written until then belongs to the ticket.
    /// </summary>
    public IEnumerable<TicketSection> Sections()
    {
        var untilQuestion = comments.TakeWhile(comment => !comment.IsQuestion()).Count();
        return comments
            .Where((comment, position) => comment.IsFromPerson() && (position < untilQuestion || !comment.IsAnswer()))
            .Select(comment => comment.ToSection());
    }

    public IReadOnlyList<Remark> RemarksAfter(string key) =>
    [
        .. comments.SkipWhile(comment => !comment.Carries(key)).Skip(1)
            .Where(comment => comment.IsFromPerson())
            .Select(comment => comment.ToRemark())
    ];
}
