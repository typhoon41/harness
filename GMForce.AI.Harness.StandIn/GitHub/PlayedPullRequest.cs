using System.Text.Json.Serialization;
using GMForce.AI.Harness.StandIn.Scenario;

namespace GMForce.AI.Harness.StandIn.GitHub;

internal sealed record PlayedPullRequest(string Title, string Head, string Base, string Body, bool Draft)
{
    public int Number { get; init; }

    /// <summary>What the harness has written.</summary>
    [JsonIgnore]
    public IReadOnlyList<PlayedComment> Comments { get; init; } = [];

    /// <summary>The commit on the base branch. Null while it is not merged.</summary>
    [JsonIgnore]
    public string? MergeCommit { get; init; }

    [JsonPropertyName("html_url")]
    public string Url => $"https://github.example/{RemoteRepository.Name}/pull/{Number}";
}
