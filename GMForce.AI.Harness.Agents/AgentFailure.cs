namespace GMForce.AI.Harness.Agents;

public record AgentFailure(string Reason) : AgentOutcome
{
    public override Task<AgentAnswer?> Settle(IAllowance allowance, CancellationToken cancellationToken) =>
        throw new AgentFailedException(Reason);
}
