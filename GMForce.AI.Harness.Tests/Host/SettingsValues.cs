using Microsoft.Extensions.Configuration;

namespace GMForce.AI.Harness.Tests.Host;

/// <summary>The shipped defaults and the example files, with the values a project has to fill in.</summary>
internal static class SettingsValues
{
    public const string Secret = "a-secret-value";

    /// <summary>The account of the only person in the example file, on the pull requests and on the tickets.</summary>
    public const string Owner = "the-owner";

    private static readonly string Folder = Path.Combine(AppContext.BaseDirectory, "Settings");

    public static IConfiguration Example(params IEnumerable<KeyValuePair<string, string?>> changes) =>
        Shipped().AddJsonFile(Path.Combine(Folder, "agents.example.json"))
            .AddInMemoryCollection(Project).AddInMemoryCollection(People).AddInMemoryCollection(changes).Build();

    public static IConfiguration Unfilled(string source) => Shipped()
        .AddJsonFile(Path.Combine(Folder, "agents.example.json"))
        .AddInMemoryCollection([KeyValuePair.Create<string, string?>("Harness:Tickets:Source", source)])
        .Build();

    /// <summary>Everything is filled in, but nobody has written an <c>agents.json</c>.</summary>
    public static IConfiguration WithoutAgents() => Shipped().AddInMemoryCollection(Project).Build();

    /// <summary>The shipped logging, reduced to the files of the stages and the decisions. GMForce.Bricks sets the level of "Microsoft" in its code.</summary>
    public static IConfiguration LogFiles(string folder) => new ConfigurationBuilder()
        .AddInMemoryCollection(Shipped().Build().AsEnumerable().Where(setting => !IsOtherSink(setting.Key)))
        .AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Serilog:WriteTo:LogFiles:Args:folder"] = folder,
            ["Serilog:MinimumLevel:Override:Microsoft"] = "Warning"
        })
        .Build();

    private static Dictionary<string, string?> Project => new()
    {
        ["Harness:AzureBoards:Url"] = "https://boards.example/organisation",
        ["Harness:AzureBoards:Project"] = "Some project",
        ["Harness:Jira:Url"] = "https://jira.example",
        ["Harness:Jira:Project"] = "PROJ",
        ["Harness:Jira:Email"] = "somebody@company.example",
        ["Harness:Tickets:Token"] = Secret,
        ["Harness:GitHub:Token"] = Secret,
        ["Harness:Claude:OAuthToken"] = Secret,
        ["Harness:Repository:Url"] = "https://git.example/owner/project"
    };

    private static Dictionary<string, string?> People => new()
    {
        ["Humans:owner:GitHub"] = Owner,
        ["Humans:owner:Tracker"] = Owner
    };

    private static IConfigurationBuilder Shipped() => new ConfigurationBuilder()
        .AddJsonFile(Path.Combine(Folder, "appsettings.json"))
        .AddJsonFile(Path.Combine(Folder, "harness.example.json"));

    private static bool IsOtherSink(string setting) =>
        setting.StartsWith("Serilog:WriteTo:Console", StringComparison.Ordinal) || setting.StartsWith("Serilog:WriteTo:Store", StringComparison.Ordinal);
}
