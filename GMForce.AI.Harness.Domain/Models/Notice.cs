namespace GMForce.AI.Harness.Domain.Models;

/// <summary>A comment owed to the ticket. It stays with the run until the ticket source has accepted it.</summary>
public record Notice(string Text, bool RemovesFlag, bool IsDelivered)
{
    public static Notice Comment(string text) => new(text, false, false);

    public static Notice CommentAndUnflag(string text) => new(text, true, false);
}
