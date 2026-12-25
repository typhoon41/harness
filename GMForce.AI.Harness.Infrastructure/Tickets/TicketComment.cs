using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.Infrastructure.Tickets;

/// <summary>A comment on a ticket. Each one the harness writes ends with its key, so it is recognised later.</summary>
public record TicketComment(string Author, string Text)
{
    private const string Signature = "harness:";

    /// <summary>The harness's own comments are left out of the ticket, so they never change its text.</summary>
    public bool IsFromPerson() => !Text.Contains(Signature, StringComparison.Ordinal);

    public bool Carries(string key) => Text.Contains(SignatureFor(key), StringComparison.Ordinal);

    public TicketSection ToSection() => new($"Comment by {Author}", PlainText.Of(Text));

    public static string SignatureFor(string key) => $"{Signature}{key}";
}
