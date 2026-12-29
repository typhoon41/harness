namespace GMForce.AI.Harness.Services.Runs.Delivery;

/// <summary>A person merges the pull request, or tells the harness to do it.</summary>
public class AwaitHumanMerge : IRouteToTest
{
    public string Name => "AwaitHumanMerge";

    public bool MergesUnseen => false;

    public IReadOnlyList<string> Stages => [MergeApprovalStage.StageName, MergingStage.StageName];
}
