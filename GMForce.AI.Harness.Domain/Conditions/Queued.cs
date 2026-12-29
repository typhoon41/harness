namespace GMForce.AI.Harness.Domain.Conditions;

public record Queued : RunCondition
{
    public override string Describe(string stage) => "Queued";
}
