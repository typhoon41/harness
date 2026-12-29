namespace GMForce.AI.Harness.Domain.Models;

/// <param name="WhyNoTicket">Why no other ticket is taken for now, as sentences. Null when one could be.</param>
public record Overview(
    DateTimeOffset? LastPoll,
    string? Problem,
    DateTimeOffset? PausedUntil,
    string? WhyNoTicket,
    IReadOnlyList<ObservedRun> Runs);
