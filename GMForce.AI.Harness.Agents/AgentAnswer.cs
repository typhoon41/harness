namespace GMForce.AI.Harness.Agents;

/// <param name="Content">An instance of <see cref="AgentRequest.Answer"/>.</param>
public record AgentAnswer(object Content, decimal SessionCost) : AgentOutcome
{
    public override async Task<AgentAnswer?> Settle(IAllowance allowance, CancellationToken cancellationToken)
    {
        await allowance.Reopen(cancellationToken);
        return this;
    }
}
