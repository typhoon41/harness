namespace GMForce.AI.Harness.Services.Runs.Delivery;

public class MergeAfterReview : IRouteToTest
{
    public const string RouteName = "MergeAfterReview";

    public string Name => RouteName;

    public bool MergesUnseen => true;

    public IReadOnlyList<string> Stages => [MergingStage.StageName];
}
