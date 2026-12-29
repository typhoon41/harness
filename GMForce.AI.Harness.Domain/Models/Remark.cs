namespace GMForce.AI.Harness.Domain.Models;

/// <summary>Something a person wrote on a ticket or a pull request.</summary>
/// <param name="Account">Identifies the person there. A display name is not enough, because everybody chooses their own.</param>
public record Remark(string Account, string Text);
