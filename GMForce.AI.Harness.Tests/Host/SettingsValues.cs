using Microsoft.Extensions.Configuration;

namespace GMForce.AI.Harness.Tests.Host;

/// <summary>The shipped defaults and the example file, with the values a project has to fill in.</summary>
internal static class SettingsValues
{
    public const string Secret = "a-secret-value";

    private static readonly string Folder = Path.Combine(AppContext.BaseDirectory, "Settings");

    public static IConfiguration Example(params IEnumerable<KeyValuePair<string, string?>> changes) => new ConfigurationBuilder()
        .AddJsonFile(Path.Combine(Folder, "appsettings.json"))
        .AddJsonFile(Path.Combine(Folder, "harness.example.json"))
        .AddInMemoryCollection(Project)
        .AddInMemoryCollection(changes)
        .Build();

    public static IConfiguration Unfilled(string source) => new ConfigurationBuilder()
        .AddJsonFile(Path.Combine(Folder, "appsettings.json"))
        .AddJsonFile(Path.Combine(Folder, "harness.example.json"))
        .AddInMemoryCollection([KeyValuePair.Create<string, string?>("Harness:Tickets:Source", source)])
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
}
