namespace GMForce.AI.Harness.Domain.Claude;

/// <param name="Exists">True once Claude has been started with this id, so it must be resumed instead of created.</param>
public record ClaudeSession(Guid Id, bool Exists);
