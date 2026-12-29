namespace GMForce.AI.Harness.Domain.Models;

/// <param name="What">What the run waits for, as the end of a sentence.</param>
/// <param name="Since">When the run's stage began to wait. It stays the same while what is missing changes.</param>
public record Wait(string What, DateTimeOffset Since);
