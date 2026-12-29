namespace GMForce.AI.Harness.Domain.Models;

/// <summary>A comment owed to a ticket. It stays stored until the ticket source has accepted it.</summary>
/// <param name="Id">Grows with time, so notices are delivered in the order they were written.</param>
/// <param name="Key">Identifies the comment on the ticket, so that repeating a delivery does not post it twice.</param>
public record Notice(Guid Id, string Key, Guid RunId, string Tracker, string TicketId, string Text, bool RemovesFlag)
{
    public static Notice Comment(TicketRun run, string text, DateTimeOffset now) => For(run, text, false, now);

    public static Notice CommentAndUnflag(TicketRun run, string text, DateTimeOffset now) => For(run, text, true, now);

    private static Notice For(TicketRun run, string text, bool removesFlag, DateTimeOffset now)
    {
        var id = Guid.CreateVersion7(now);
        return new Notice(id, id.ToString("N"), run.Id, run.State.Ticket.Tracker, run.State.Ticket.Id, text, removesFlag);
    }
}
