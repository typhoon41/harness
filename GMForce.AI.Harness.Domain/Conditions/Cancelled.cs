namespace GMForce.AI.Harness.Domain.Conditions;

public record Cancelled : RunCondition
{
    public override bool IsFinished => true;

    public override bool AllowsNewRun => true;

    public override string Describe(string stage) => "Cancelled";
}
