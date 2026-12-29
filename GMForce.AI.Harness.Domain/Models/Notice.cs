namespace GMForce.AI.Harness.Domain.Models;

/// <summary>Something the run owes to a page outside. It stays stored until that page has accepted it.</summary>
/// <param name="Id">Grows with time, so notices are delivered in the order they were written.</param>
/// <param name="Key">Identifies the comment on the page, so that repeating a delivery does not post it twice.</param>
/// <param name="Channel">The name of the channel that delivers it.</param>
public record Notice(Guid Id, string Key, Guid RunId, string Tracker, string TicketId, string Channel, string Text, bool RemovesFlag)
{
    /// <summary>Starts the key of every question. The other keys are numbers, so a question can be told from what needs no answer.</summary>
    public const string QuestionMark = "question";

    public Notice AsQuestion() => this with { Key = $"{QuestionMark}{Key}" };

    public static Notice For(TicketRun run, string channel, string text, DateTimeOffset now)
    {
        var id = Guid.CreateVersion7(now);
        return new Notice(id, id.ToString("N"), run.Id, run.State.Ticket.Tracker, run.State.Ticket.Id, channel, text, false);
    }
}
