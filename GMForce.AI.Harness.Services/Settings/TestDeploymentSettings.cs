using GMForce.AI.Harness.Services.Runs.Delivery;

namespace GMForce.AI.Harness.Services.Settings;

/// <summary>How an accepted change reaches the test environment. Whoever builds the base branch also deploys it there.</summary>
public class TestDeploymentSettings
{
    /// <summary>The name of an <see cref="IRouteToTest"/>.</summary>
    public string Route { get; init; } = MergeAfterReview.RouteName;

    /// <summary>What has to be green on the pull request before the harness merges it.</summary>
    public IReadOnlyList<string> RequiredChecks { get; init; } = [];

    /// <summary>The check that turns green on a commit of the base branch once it is on the test environment.</summary>
    public string DeployedCheck { get; init; } = "";

    public string MergeMethod { get; init; } = "squash";

    /// <summary>A person is asked when something outside takes longer.</summary>
    public TimeSpan LongestWait { get; init; } = TimeSpan.FromHours(2);
}
