using System.Net;
using System.Net.Http.Headers;
using System.Net.Mime;
using System.Text;
using System.Text.Json;
using GMForce.AI.Harness.Infrastructure.Tickets;

namespace GMForce.AI.Harness.Infrastructure.AzureBoards;

/// <summary>Calls the Azure Boards REST API and turns its refusals into messages that name the cause.</summary>
public class AzureBoardsClient
{
    private const string ClientName = "AzureBoards";
    private const string PatchMediaType = "application/json-patch+json";
    private readonly HttpClient _client;

    public AzureBoardsClient(IHttpClientFactory clients, AzureBoardsSettings settings, TicketSettings tickets)
    {
        _client = clients.CreateClient(ClientName);
        _client.BaseAddress = new Uri($"{settings.Url?.AbsoluteUri.TrimEnd('/')}/{Uri.EscapeDataString(settings.Project)}/_apis/wit/");
        _client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue(MediaTypeNames.Application.Json));
        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Basic", Convert.ToBase64String(Encoding.UTF8.GetBytes($":{tickets.Token}")));
    }

    public Task<JsonElement?> Get(string address, CancellationToken cancellationToken) =>
        Send(new HttpRequestMessage(HttpMethod.Get, address), cancellationToken);

    public Task<JsonElement?> Post(string address, object body, CancellationToken cancellationToken) =>
        Send(new HttpRequestMessage(HttpMethod.Post, address) { Content = JsonContent.Create(body) }, cancellationToken);

    /// <summary>Returns null when the work item is gone or was changed by somebody else in the meantime.</summary>
    public Task<JsonElement?> Patch(string address, object changes, CancellationToken cancellationToken) =>
        Send(new HttpRequestMessage(HttpMethod.Patch, address)
        {
            Content = JsonContent.Create(changes, new MediaTypeHeaderValue(PatchMediaType))
        }, cancellationToken);

    private async Task<JsonElement?> Send(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        using (request)
        {
            using var response = await _client.SendAsync(request, cancellationToken);
            if (response.StatusCode is HttpStatusCode.NotFound or HttpStatusCode.PreconditionFailed or HttpStatusCode.Conflict)
            {
                return null;
            }
            // A refused token is answered with a sign-in page and a successful status.
            if (response.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.NonAuthoritativeInformation
                || response.Content.Headers.ContentType?.MediaType == MediaTypeNames.Text.Html)
            {
                throw new InvalidOperationException("Azure Boards refused the token. Check that it is valid and may read and write work items.");
            }
            if (!response.IsSuccessStatusCode)
            {
                var body = await response.Content.ReadAsStringAsync(cancellationToken);
                throw new HttpRequestException(
                    $"Azure Boards answered {(int)response.StatusCode} to {request.Method} {request.RequestUri?.AbsolutePath}: {body}",
                    null, response.StatusCode);
            }
            return await response.Content.ReadFromJsonAsync<JsonElement>(cancellationToken);
        }
    }
}
