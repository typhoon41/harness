using System.Net;
using System.Net.Http.Headers;
using System.Net.Mime;
using System.Text;
using System.Text.Json;
using GMForce.AI.Harness.Infrastructure.Tickets;

namespace GMForce.AI.Harness.Infrastructure.Jira;

/// <summary>Calls the REST API of Jira Cloud and turns its refusals into messages that name the cause.</summary>
public class JiraClient
{
    private const string ClientName = "Jira";
    private readonly HttpClient _client;

    public JiraClient(IHttpClientFactory clients, JiraSettings settings, TicketSettings tickets)
    {
        _client = clients.CreateClient(ClientName);
        _client.BaseAddress = new Uri($"{(settings.ApiUrl ?? settings.Url)?.AbsoluteUri.TrimEnd('/')}/rest/api/3/");
        _client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue(MediaTypeNames.Application.Json));
        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Basic", Convert.ToBase64String(Encoding.UTF8.GetBytes($"{settings.Email}:{tickets.Token}")));
    }

    /// <summary>Jira treats a wrong or expired token as an anonymous visitor, who finds no tickets. Only this address refuses it.</summary>
    public async Task ConfirmToken(CancellationToken cancellationToken)
    {
        using var response = await Send(HttpMethod.Get, "myself", null, cancellationToken);
        await Accept(response, cancellationToken);
    }

    /// <summary>Returns null when the issue is gone.</summary>
    public async Task<JsonElement?> Get(string address, CancellationToken cancellationToken)
    {
        using var response = await Send(HttpMethod.Get, address, null, cancellationToken);
        return await IsGone(response, cancellationToken) ? null : await response.Content.ReadFromJsonAsync<JsonElement>(cancellationToken);
    }

    public Task Post(string address, object body, CancellationToken cancellationToken) =>
        Change(HttpMethod.Post, address, body, cancellationToken);

    public Task Put(string address, object body, CancellationToken cancellationToken) =>
        Change(HttpMethod.Put, address, body, cancellationToken);

    /// <summary>An issue that is gone needs no change any more.</summary>
    private async Task Change(HttpMethod method, string address, object body, CancellationToken cancellationToken)
    {
        using var response = await Send(method, address, JsonContent.Create(body), cancellationToken);
        _ = await IsGone(response, cancellationToken);
    }

    private async Task<HttpResponseMessage> Send(HttpMethod method, string address, HttpContent? content, CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(method, address);
        request.Content = content;
        return await _client.SendAsync(request, cancellationToken);
    }

    private async Task<bool> IsGone(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            await ConfirmToken(cancellationToken);
            return true;
        }
        await Accept(response, cancellationToken);
        return false;
    }

    private static async Task Accept(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        if (response.StatusCode == HttpStatusCode.Unauthorized)
        {
            throw new InvalidOperationException(
                "Jira refused the token. Check that it has not expired and belongs to the account in Harness:Jira:Email. "
                + "A token with scopes also needs Harness:Jira:ApiUrl.");
        }
        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync(cancellationToken);
            throw new HttpRequestException(
                $"Jira answered {(int)response.StatusCode} to {response.RequestMessage?.Method} {response.RequestMessage?.RequestUri?.AbsolutePath}: {body}",
                null, response.StatusCode);
        }
    }
}
