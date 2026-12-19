namespace GMForce.AI.Harness.Domain.Models;

public record Overview(DateTimeOffset? LastPoll, string? Problem, DateTimeOffset? PausedUntil, IReadOnlyList<ObservedRun> Runs);
