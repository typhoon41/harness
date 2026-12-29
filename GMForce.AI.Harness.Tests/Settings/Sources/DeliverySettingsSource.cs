using GMForce.AI.Harness.Tests.Delivery;

namespace GMForce.AI.Harness.Tests.Settings.Sources;

/// <summary>The stages that a project can switch on, and what it can get wrong with them.</summary>
internal static class DeliverySettingsSource
{
    private const string Deployment = "Stages:TestDeployment";

    public static IEnumerable<TestCaseData> Cases
    {
        get
        {
            yield return Row("every stage is on", new DeliverySettingsData(DeliverySettings.Everything));
            yield return Row("a person merges, so no check is required", new DeliverySettingsData(new Dictionary<string, string?>
            {
                [$"{Deployment}:Enabled"] = "true",
                [$"{Deployment}:Route"] = "AwaitHumanMerge",
                [$"{Deployment}:DeployedCheck"] = "Deploy to test"
            }));
            yield return Row("nothing is filled in", new DeliverySettingsData(SwitchedOn("TestDeployment"),
                $"{Deployment}:DeployedCheck", $"{Deployment}:RequiredChecks"));
            yield return Row("unknown route", Changed("Route", "Rocket"));
            yield return Row("unknown way to merge", Changed("MergeMethod", "push"));
            yield return Row("no time to wait", Changed("LongestWait", "00:00:00"));
            yield return Row("nobody to ask", Changed("Humans:0", "nobody") with { Refused = [$"{Deployment}:Humans"] });
            yield return Row("testing without an address", new DeliverySettingsData(
                new Dictionary<string, string?>(DeliverySettings.Testing) { ["Stages:Testing:Url"] = "" }, "Stages:Testing:Url"));
            yield return Row("notice without a deployment", new DeliverySettingsData(SwitchedOn("ProductionNotice"), "Stages:ProductionNotice"));
            yield return Row("no review", new DeliverySettingsData(
                new Dictionary<string, string?> { ["Stages:Review:Enabled"] = "false" }, "Stages:Review:Enabled"));
        }
    }

    private static Dictionary<string, string?> SwitchedOn(string stage) => new() { [$"Stages:{stage}:Enabled"] = "true" };

    /// <summary>Everything is right except this one value of the deployment.</summary>
    private static DeliverySettingsData Changed(string name, string value) =>
        new(new Dictionary<string, string?>(DeliverySettings.Deployment) { [$"{Deployment}:{name}"] = value }, $"{Deployment}:{name}");

    private static TestCaseData Row(string name, DeliverySettingsData data) => new TestCaseData(data).SetArgDisplayNames(name);
}
