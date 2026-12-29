namespace GMForce.AI.Harness.Domain.Conditions;

public record Failed : RunCondition
{
    public override bool IsFinished => true;

    public override bool KeepsWorktree => true;

    public override bool CanRetry => true;

    public override string Describe(string stage) => "Failed";
}
