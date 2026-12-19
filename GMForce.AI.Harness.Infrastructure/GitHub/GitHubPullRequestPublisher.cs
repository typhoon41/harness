using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Services.Settings;

namespace GMForce.AI.Harness.Infrastructure.GitHub;

public class GitHubPullRequestPublisher(IHttpClientFactory clients, GitHubSettings settings, HarnessSettings harness) : IPullRequestPublisher
{
    private const string ClientName = "GitHub";
    private const string GitSuffix = ".git";

    public async Task<Uri> Open(string branch, string title, string body, CancellationToken cancellationToken) =>
        await Existing(branch, cancellationToken)
        ?? await Create(new { title, body, head = branch, @base = harness.Repository.BaseBranch, draft = false }, cancellationToken);

    private async Task<Uri?> Existing(string branch, CancellationToken cancellationToken)
    {
        var owner = Repository().Split('/')[0];
        var open = await Send(HttpMethod.Get, $"?state=open&head={Uri.EscapeDataString($"{owner}:{branch}")}", null, cancellationToken);
        return open.EnumerateArray().Select(Address).FirstOrDefault();
    }

    private async Task<Uri> Create(object pullRequest, CancellationToken cancellationToken) =>
        Address(await Send(HttpMethod.Post, "", JsonContent.Create(pullRequest), cancellationToken));

    private async Task<JsonElement> Send(HttpMethod method, string query, HttpContent? content, CancellationToken cancellationToken)
    {
        var address = $"{settings.ApiUrl?.AbsoluteUri.TrimEnd('/')}/repos/{Repository()}/pulls{query}";
        using var request = new HttpRequestMessage(method, address) { Content = content };
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", settings.Token);
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/vnd.github+json"));
        request.Headers.UserAgent.Add(new ProductInfoHeaderValue("Harness", "1.0"));
        using var client = clients.CreateClient(ClientName);
        using var response = await client.SendAsync(request, cancellationToken);
        return response.IsSuccessStatusCode
            ? await response.Content.ReadFromJsonAsync<JsonElement>(cancellationToken)
            : throw new HttpRequestException(
                $"GitHub answered {(int)response.StatusCode} to {method} pulls: {await response.Content.ReadAsStringAsync(cancellationToken)}",
                null, response.StatusCode);
    }

    private string Repository()
    {
        var path = harness.Repository.Url?.AbsolutePath.Trim('/') ?? "";
        return path.EndsWith(GitSuffix, StringComparison.OrdinalIgnoreCase) ? path[..^GitSuffix.Length] : path;
    }

    private static Uri Address(JsonElement pullRequest) => new(pullRequest.GetProperty("html_url").ToString());
}
