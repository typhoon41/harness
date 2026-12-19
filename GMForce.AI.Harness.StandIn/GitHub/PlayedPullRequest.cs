using System.Text.Json.Serialization;

namespace GMForce.AI.Harness.StandIn.GitHub;

internal sealed record PlayedPullRequest(string Title, string Head, string Base, string Body, bool Draft)
{
    [JsonPropertyName("html_url")]
    public string Url => $"http://pull-requests.example/{Head}";
}
