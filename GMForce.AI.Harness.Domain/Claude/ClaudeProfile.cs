namespace GMForce.AI.Harness.Domain.Claude;

public record ClaudeProfile(string Model, string Effort, IReadOnlyList<string> Tools);
