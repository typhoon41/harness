namespace GMForce.AI.Harness.Domain.Contracts;

/// <summary>What each running Claude is doing right now, for the status page only.</summary>
public interface IRunActivity
{
    void Report(Guid runId, string activity);

    string? Latest(Guid runId);

    void Forget(Guid runId);
}
