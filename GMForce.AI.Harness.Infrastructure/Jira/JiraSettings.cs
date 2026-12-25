using GMForce.AI.Harness.Services.Settings;

namespace GMForce.AI.Harness.Infrastructure.Jira;

public class JiraSettings
{
    public const string Section = $"{HarnessSettings.Section}:Jira";

    /// <summary>The site people open, such as <c>https://company.atlassian.net</c>.</summary>
    public Uri? Url { get; init; }

    /// <summary>Only for a token with scopes, which Jira accepts at <c>https://api.atlassian.com/ex/jira/{cloudId}</c> and not at the site.</summary>
    public Uri? ApiUrl { get; init; }

    /// <summary>The project's key, such as <c>PROJ</c>.</summary>
    public string Project { get; init; } = "";

    /// <summary>The address of the Atlassian account the token belongs to.</summary>
    public string Email { get; init; } = "";

    /// <summary>How commits and pull requests mention a ticket.</summary>
    public string ReferencePattern { get; init; } = "";

    public IReadOnlyList<string> IgnoredStates { get; init; } = [];

    /// <summary>Ids of the fields that make up the ticket's text, besides its title and comments, such as <c>customfield_10035</c>.</summary>
    public IReadOnlyList<string> TextFields { get; init; } = [];
}
