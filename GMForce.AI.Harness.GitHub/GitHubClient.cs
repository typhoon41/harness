using System.Net.Http.Headers;
using System.Text.Json;
using GMForce.AI.Harness.Services.Settings;

namespace GMForce.AI.Harness.GitHub;

/// <summary>Calls the part of GitHub's REST API that belongs to the configured repository.</summary>
public class GitHubClient(IHttpClientFactory clients, GitHubSettings settings, HarnessSettings harness)
{
    private const string ClientName = "GitHub";
    private const string GitSuffix = ".git";
    private const int PageSize = 100;

    public string Owner => Repository().Split('/')[0];

    /// <param name="address">Relative to the repository, such as <c>pulls/7</c>.</param>
    /// <param name="body">Null for a request without content.</param>
    public async Task<JsonElement> Send(HttpMethod method, string address, object? body, CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(method, $"{settings.ApiUrl?.AbsoluteUri.TrimEnd('/')}/repos/{Repository()}/{address}");
        request.Content = body is null ? null : JsonContent.Create(body);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", settings.Token);
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/vnd.github+json"));
        request.Headers.UserAgent.Add(new ProductInfoHeaderValue("Harness", "1.0"));
        using var client = clients.CreateClient(ClientName);
        using var response = await client.SendAsync(request, cancellationToken);
        return response.IsSuccessStatusCode
            ? await response.Content.ReadFromJsonAsync<JsonElement>(cancellationToken)
            : throw new HttpRequestException(
                $"GitHub answered {(int)response.StatusCode} to {method} {address}: {await response.Content.ReadAsStringAsync(cancellationToken)}",
                null, response.StatusCode);
    }

    /// <summary>Reads every page of a list.</summary>
    public async Task<IReadOnlyList<JsonElement>> List(string address, CancellationToken cancellationToken)
    {
        List<JsonElement> result = [];
        for (var page = 1; result.Count == (page - 1) * PageSize; page++)
        {
            var found = await Send(HttpMethod.Get, $"{address}?per_page={PageSize}&page={page}", null, cancellationToken);
            result.AddRange(found.EnumerateArray());
        }

        return result;
    }

    private string Repository()
    {
        var path = harness.Repository.Url?.AbsolutePath.Trim('/') ?? "";
        return path.EndsWith(GitSuffix, StringComparison.OrdinalIgnoreCase) ? path[..^GitSuffix.Length] : path;
    }
}
