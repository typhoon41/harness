using Autofac;
using GMForce.AI.Harness.Api;
using GMForce.AI.Harness.Infrastructure.Configuration;
using GMForce.AI.Harness.Tests.Host;
using GMForce.AI.Harness.Tests.Settings.Sources;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;

namespace GMForce.AI.Harness.Tests.Settings;

internal sealed class SettingsFixture
{
    private const string Incomplete = "The settings are incomplete:";
    private static readonly string[] AlwaysRequired =
    [
        "Harness:Claude:OAuthToken", "Harness:GitHub:Token", "Harness:Repository:Url", "Harness:Tickets:Token",
        "Humans:owner:GitHub", "Humans:owner:Tracker"
    ];

    [TestCaseSource(typeof(TrackerSettingsSource), nameof(TrackerSettingsSource.Cases))]
    public void AcceptFilledExample(TrackerSettingsData data)
    {
        var problems = Problems(SettingsValues.Example(Setting("Tickets:Source", data.Source)));

        problems.ShouldEqual("");
    }

    [TestCaseSource(typeof(TrackerSettingsSource), nameof(TrackerSettingsSource.Cases))]
    public void NameEveryMissingValue(TrackerSettingsData data)
    {
        var problems = Problems(SettingsValues.Unfilled(data.Source));

        NamesIn(problems).ShouldEqual([.. AlwaysRequired.Concat(data.Required).Order()]);
    }

    [TestCaseSource(typeof(RefusedSettingSource), nameof(RefusedSettingSource.Cases))]
    public void RefuseSetting(RefusedSettingData data)
    {
        var changes = new Dictionary<string, string?>([Setting("Tickets:Source", data.Source)]) { [data.Name] = data.Value };

        var problems = Problems(SettingsValues.Example(changes));

        NamesIn(problems).ShouldEqual([data.Refused]);
    }

    [Test]
    public void NameEveryStageWithoutAgents()
    {
        var problems = Problems(SettingsValues.WithoutAgents());

        NamesIn(problems).ShouldEqual(
        [
            "Stages:Coding:Agents", "Stages:Coding:Humans", "Stages:Coding:Tools",
            "Stages:Estimation:Agents", "Stages:Estimation:Tools",
            "Stages:Review:Agents", "Stages:Review:Humans", "Stages:Review:Tools"
        ]);
    }

    [Test]
    public void NeverPrintSecret()
    {
        var problems = Problems(SettingsValues.Example(Setting("Repository:Url", $"https://user:{SettingsValues.Secret}@git.example/owner/project")));

        Assert.That(problems, Does.Contain("Harness:Repository:Url").And.Not.Contain(SettingsValues.Secret));
    }

    private static KeyValuePair<string, string?> Setting(string name, string value) => new($"Harness:{name}", value);

    private static string[] NamesIn(string problems) =>
        [.. problems.Split('\n').Where(line => line != Incomplete).Select(line => line.Split(' ')[1]).Order()];

    private static string Problems(IConfiguration configuration)
    {
        var builder = WebApplication.CreateSlimBuilder();
        builder.Configuration.Sources.Clear();
        _ = builder.Configuration.AddConfiguration(configuration);
        try
        {
            HarnessHost.ConfigureContainer(builder, new ContainerBuilder());
            return "";
        }
        catch (InvalidSettingsException exception)
        {
            return exception.Message;
        }
    }
}
