using GMForce.AI.Harness.Agents.Settings;
using GMForce.AI.Harness.Services.Runs.Delivery;
using GMForce.AI.Harness.Services.Runs.Stages;
using GMForce.AI.Harness.Services.Settings;

namespace GMForce.AI.Harness.Services.Runs;

/// <summary>Builds the chain from the stages every run passes and those the settings switch on.</summary>
public class StageOrder(ProcessSettings process, TestDeploymentSettings deployment, IEnumerable<IRouteToTest> routes)
{
    public StageChain Chain() => new(
    [
        EstimationStage.StageName,
        CodingStage.StageName,
        PublishingStage.StageName,
        ReviewStage.StageName,
        .. routes.Where(route => process.Includes(TestDeploymentStage.StageName) && route.Name == deployment.Route).SelectMany(route => route.Stages),
        .. Optional.Where(process.Includes),
        HandoverStage.StageName
    ]);

    private static IReadOnlyList<string> Optional => [TestDeploymentStage.StageName, TestingStage.StageName, ProductionNoticeStage.StageName];
}
