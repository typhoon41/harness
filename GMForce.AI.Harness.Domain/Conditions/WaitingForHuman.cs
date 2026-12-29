namespace GMForce.AI.Harness.Domain.Conditions;

public record WaitingForHuman : RunCondition
{
    public override bool IsWaitingForHuman => true;

    public override string Describe(string stage) => "Waiting for you";
}
