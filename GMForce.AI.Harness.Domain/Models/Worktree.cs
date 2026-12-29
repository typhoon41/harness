namespace GMForce.AI.Harness.Domain.Models;

/// <param name="Base">What git calls the base branch inside the worktree.</param>
public record Worktree(Guid RunId, string Folder, string Branch, string Base);
