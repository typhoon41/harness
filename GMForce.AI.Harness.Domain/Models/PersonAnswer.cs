namespace GMForce.AI.Harness.Domain.Models;

/// <param name="Decision">What the person decided, as the end of a sentence that starts with the name.</param>
/// <param name="Text">What else the person wrote. Can be empty.</param>
public record PersonAnswer(string Person, string Decision, string Text);
