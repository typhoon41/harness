using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.Infrastructure.Tickets;

/// <summary>Every comment on a ticket, oldest first, whoever wrote it.</summary>
public class CommentThread(IReadOnlyList<TicketComment> comments)
{
    public bool Has(string key) => comments.Any(comment => comment.Carries(key));

    public IEnumerable<TicketSection> Sections() => comments.Where(comment => comment.IsPartOfTicket()).Select(comment => comment.ToSection());

    public IReadOnlyList<Remark> RemarksAfter(string key) =>
    [
        .. comments.SkipWhile(comment => !comment.Carries(key)).Skip(1)
            .Where(comment => comment.IsFromPerson())
            .Select(comment => comment.ToRemark())
    ];
}
