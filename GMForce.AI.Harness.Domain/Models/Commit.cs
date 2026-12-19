namespace GMForce.AI.Harness.Domain.Models;

public record Commit(string Id, string Subject, string Body)
{
    public bool Mentions(string reference) =>
        Body.Split('\n').Any(line => string.Equals(line.Trim(), reference, StringComparison.Ordinal));
}
