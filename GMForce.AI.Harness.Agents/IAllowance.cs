namespace GMForce.AI.Harness.Agents;

/// <summary>What the agents may still use. While it is spent, no agent starts.</summary>
public interface IAllowance
{
    Task WaitUntilOpen(CancellationToken cancellationToken);

    /// <param name="resetsAt">Null when the provider did not say when there will be a new allowance.</param>
    Task Close(DateTimeOffset? resetsAt, CancellationToken cancellationToken);

    Task Reopen(CancellationToken cancellationToken);
}
