using GMForce.AI.Harness.Tests.Host;
using GMForce.AI.Harness.Tests.Settings.Sources;

namespace GMForce.AI.Harness.Tests.Settings;

internal sealed class SettingsFixture
{
    private static readonly string[] AlwaysRequired =
    [
        "Harness:Claude:OAuthToken", "Harness:GitHub:Token", "Harness:Repository:Url", "Harness:Tickets:Token",
        "Humans:owner:GitHub", "Humans:owner:Tracker"
    ];

    [TestCaseSource(typeof(TrackerSettingsSource), nameof(TrackerSettingsSource.Cases))]
    public void AcceptFilledExample(TrackerSettingsData data)
    {
        var problems = SettingsProblems.Of(SettingsValues.Example(Setting("Tickets:Source", data.Source)));

        problems.ShouldEqual("");
    }

    [TestCaseSource(typeof(TrackerSettingsSource), nameof(TrackerSettingsSource.Cases))]
    public void NameEveryMissingValue(TrackerSettingsData data)
    {
        var refused = SettingsProblems.NamesOf(SettingsValues.Unfilled(data.Source));

        refused.ShouldEqual([.. AlwaysRequired.Concat(data.Required).Order()]);
    }

    [TestCaseSource(typeof(RefusedSettingSource), nameof(RefusedSettingSource.Cases))]
    public void RefuseSetting(RefusedSettingData data)
    {
        var changes = new Dictionary<string, string?>([Setting("Tickets:Source", data.Source)]) { [data.Name] = data.Value };

        var refused = SettingsProblems.NamesOf(SettingsValues.Example(changes));

        refused.ShouldEqual([data.Refused]);
    }

    [TestCaseSource(typeof(DeliverySettingsSource), nameof(DeliverySettingsSource.Cases))]
    public void CheckStagesAfterReview(DeliverySettingsData data)
    {
        var refused = SettingsProblems.NamesOf(SettingsValues.Example(data.Settings));

        refused.ShouldEqual([.. data.Refused]);
    }

    [Test]
    public void NameEveryStageWithoutAgents()
    {
        var refused = SettingsProblems.NamesOf(SettingsValues.WithoutAgents());

        refused.ShouldEqual(
        [
            "Stages:Coding:Agents", "Stages:Coding:Humans", "Stages:Coding:Tools",
            "Stages:Estimation:Agents", "Stages:Estimation:Tools",
            "Stages:Review:Agents", "Stages:Review:Humans", "Stages:Review:Tools"
        ]);
    }

    [Test]
    public void NeverPrintSecret()
    {
        var address = Setting("Repository:Url", $"https://user:{SettingsValues.Secret}@git.example/owner/project");

        var problems = SettingsProblems.Of(SettingsValues.Example(address));

        Assert.That(problems, Does.Contain("Harness:Repository:Url").And.Not.Contain(SettingsValues.Secret));
    }

    private static KeyValuePair<string, string?> Setting(string name, string value) => new($"Harness:{name}", value);
}
