using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.Domain.Contracts;

/// <summary>What a person can see on the status page.</summary>
public interface IRunObserver
{
    Task<Overview> Observe(CancellationToken cancellationToken);
}
