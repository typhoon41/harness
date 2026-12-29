using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.Infrastructure.Tickets;

/// <summary>A comment on a ticket. Each one the harness writes ends with its key, so it is recognised later.</summary>
/// <param name="Author">The name people see.</param>
/// <param name="Account">Identifies the author, unlike the name.</param>
/// <param name="Text">The text as HTML.</param>
public record TicketComment(string Author, string Account, string Text)
{
    private const string Signature = "harness:";

    /// <summary>
    /// The harness's own comments and the answers to them are left out of the ticket, so they never change its text. Otherwise an
    /// answer would make the run start over.
    /// </summary>
    public bool IsPartOfTicket() => !IsAnswer() && !IsSigned();

    /// <remarks>An answer can quote the question together with its signature.</remarks>
    public bool IsFromPerson() => IsAnswer() || !IsSigned();

    public bool Carries(string key) => Text.Contains(SignatureFor(key), StringComparison.Ordinal);

    public TicketSection ToSection() => new($"Comment by {Author}", PlainText.Of(Text));

    public Remark ToRemark() => new(Account, PlainText.Of(Text));

    public static string SignatureFor(string key) => $"{Signature}{key}";

    private bool IsAnswer() => AnswerPrefix.IsIn(PlainText.Of(Text));

    private bool IsSigned() => Text.Contains(Signature, StringComparison.Ordinal);
}
