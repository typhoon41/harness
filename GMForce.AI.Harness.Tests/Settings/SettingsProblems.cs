using Autofac;
using GMForce.AI.Harness.Api;
using GMForce.AI.Harness.Infrastructure.Configuration;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;

namespace GMForce.AI.Harness.Tests.Settings;

/// <summary>What the harness says about its settings when it starts with them.</summary>
internal static class SettingsProblems
{
    private const string Incomplete = "The settings are incomplete:";

    /// <summary>Empty when the harness starts.</summary>
    public static string Of(IConfiguration configuration)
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

    /// <summary>The settings that the harness refuses, in alphabetical order.</summary>
    public static string[] NamesOf(IConfiguration configuration) =>
        [.. Of(configuration).Split('\n', StringSplitOptions.RemoveEmptyEntries).Where(line => line != Incomplete).Select(line => line.Split(' ')[1]).Order()];
}
