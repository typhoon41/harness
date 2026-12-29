namespace GMForce.AI.Harness.Domain.Contracts;

/// <summary>What a person can do on the status page.</summary>
public interface IRunControl
{
    /// <summary>Returns false when the run does not exist.</summary>
    Task<bool> Retry(Guid runId, CancellationToken cancellationToken);

    /// <summary>Stops the run and takes the flag off its ticket. Returns false when the run does not exist.</summary>
    Task<bool> Cancel(Guid runId, CancellationToken cancellationToken);
}
