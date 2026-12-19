using GMForce.AI.Harness.Services.Settings;

namespace GMForce.AI.Harness.Infrastructure.AzureBoards;

public class AzureBoardsSettings
{
    public const string Section = $"{HarnessSettings.Section}:AzureBoards";

    /// <summary>The organisation's address, such as <c>https://dev.azure.com/organisation</c>.</summary>
    public Uri? Url { get; init; }

    public string Project { get; init; } = "";

    /// <summary>Only tickets with this tag are ever touched.</summary>
    public string ReadyTag { get; init; } = "";

    /// <summary>How commits and pull requests mention a ticket.</summary>
    public string ReferencePattern { get; init; } = "";

    public IReadOnlyList<string> IgnoredStates { get; init; } = [];

    /// <summary>Reference names of the fields that make up the ticket's text, besides its title and comments.</summary>
    public IReadOnlyList<string> TextFields { get; init; } = [];

    public string Token { get; init; } = "";
}
