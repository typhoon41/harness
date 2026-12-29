namespace GMForce.AI.Harness.Domain.Conditions;

/// <summary>A build or a deployment has to finish first. The run keeps its working slot, because its change is not settled yet.</summary>
public record WaitingForCheck : RunCondition
{
    public override string Describe(string stage) => stage;
}
