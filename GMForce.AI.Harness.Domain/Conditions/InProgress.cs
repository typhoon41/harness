namespace GMForce.AI.Harness.Domain.Conditions;

public record InProgress : RunCondition
{
    public override string Describe(string stage) => stage;
}
