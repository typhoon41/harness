using Autofac;
using GMForce.AI.Harness.Api;
using GMForce.AI.Harness.Infrastructure.Configuration;
using GMForce.AI.Harness.Tests.Host;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;

namespace GMForce.AI.Harness.Tests.Settings;

internal sealed class SettingsFixture
{
    private const string Incomplete = "The settings are incomplete:";
    private static readonly string[] Required =
    [
        "Harness:AzureBoards:Project", "Harness:AzureBoards:Token", "Harness:AzureBoards:Url",
        "Harness:Claude:OAuthToken", "Harness:GitHub:Token", "Harness:Repository:Url"
    ];

    [Test]
    public void AcceptFilledExample()
    {
        var problems = Problems(SettingsValues.Example());

        problems.ShouldEqual("");
    }

    [Test]
    public void NameEveryMissingValue()
    {
        var problems = Problems(SettingsValues.Unfilled());

        NamesIn(problems).ShouldEqual(Required);
    }

    [Test]
    public void RefuseEmptyFlag()
    {
        var problems = Problems(SettingsValues.Example(KeyValuePair.Create<string, string?>("Harness:AzureBoards:ReadyTag", "")));

        NamesIn(problems).ShouldEqual(["Harness:AzureBoards:ReadyTag"]);
    }

    [Test]
    public void NeverPrintSecret()
    {
        var problems = Problems(SettingsValues.Example(
            KeyValuePair.Create<string, string?>("Harness:Repository:Url", $"https://user:{SettingsValues.Secret}@git.example/owner/project")));

        Assert.That(problems, Does.Contain("Harness:Repository:Url").And.Not.Contain(SettingsValues.Secret));
    }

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
