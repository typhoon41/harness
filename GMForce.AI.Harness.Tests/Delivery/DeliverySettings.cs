using GMForce.AI.Harness.Tests.Host;

namespace GMForce.AI.Harness.Tests.Delivery;

/// <summary>Switches on the stages that the example file leaves out. Each of these contains the one before it.</summary>
internal static class DeliverySettings
{
    public const string TestEnvironment = "https://test.example/";

    /// <summary>The harness merges, and waits until the change is on the test environment.</summary>
    public static Dictionary<string, string?> Deployment => new()
    {
        ["Stages:TestDeployment:Enabled"] = "true",
        ["Stages:TestDeployment:RequiredChecks:0"] = CommitChecks.Build,
        ["Stages:TestDeployment:DeployedCheck"] = CommitChecks.Deployment,
        ["Stages:TestDeployment:LongestWait"] = "00:05:00"
    };

    public static Dictionary<string, string?> Testing => new(Deployment)
    {
        ["Stages:Testing:Enabled"] = "true",
        ["Stages:Testing:Url"] = TestEnvironment
    };

    public static Dictionary<string, string?> Everything => new(Testing) { ["Stages:ProductionNotice:Enabled"] = "true" };

    /// <summary>Like <see cref="Deployment"/>, but a person merges.</summary>
    public static Dictionary<string, string?> MergedByPerson => new(Deployment) { ["Stages:TestDeployment:Route"] = "AwaitHumanMerge" };
}
