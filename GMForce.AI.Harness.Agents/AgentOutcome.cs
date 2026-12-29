namespace GMForce.AI.Harness.Agents;

/// <summary>How a session ended. Each ending knows what it means for whoever waits for the answer.</summary>
public abstract record AgentOutcome
{
    /// <summary>Returns the answer, or null when the same session has to be continued.</summary>
    public abstract Task<AgentAnswer?> Settle(IAllowance allowance, CancellationToken cancellationToken);
}
