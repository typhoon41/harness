namespace GMForce.AI.Harness.Agents;

public record UsageSpent(DateTimeOffset? ResetsAt) : AgentOutcome
{
    public override async Task<AgentAnswer?> Settle(IAllowance allowance, CancellationToken cancellationToken)
    {
        await allowance.Close(ResetsAt, cancellationToken);
        return null;
    }
}
