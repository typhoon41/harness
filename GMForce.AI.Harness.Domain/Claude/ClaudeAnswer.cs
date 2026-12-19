namespace GMForce.AI.Harness.Domain.Claude;

/// <param name="Content">An instance of <see cref="ClaudeRequest.Answer"/>.</param>
public record ClaudeAnswer(object Content, decimal SessionCost);
