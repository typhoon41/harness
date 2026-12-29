namespace GMForce.AI.Harness.Domain.Conditions;

public record Completed : RunCondition
{
    public override bool IsFinished => true;

    public override string Describe(string stage) => "Completed";
}
