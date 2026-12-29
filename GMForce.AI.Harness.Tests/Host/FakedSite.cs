using System.Collections.Concurrent;
using System.Net;
using System.Text;
using System.Text.Json;

namespace GMForce.AI.Harness.Tests.Host;

/// <summary>
/// A web service that answers by the start of the address, longest match first, and with 404 to everything else. It accepts every
/// change and answers it with an empty object, or with what a test has put there for the method and address.
/// </summary>
/// <param name="root">What every address starts with.</param>
internal sealed class FakedSite(string root) : IDisposable
{
    private readonly Dictionary<string, (HttpStatusCode Status, string Content)> _answers = [];
    private readonly ConcurrentQueue<string> _changes = new();
    private readonly HttpMessageHandler _handler = A.Fake<HttpMessageHandler>();

    /// <summary>Everything the harness changed, as method, address and body.</summary>
    public string[] Changes => [.. _changes];

    public IHttpClientFactory Clients()
    {
        _ = A.CallTo(_handler).Where(call => call.Method.Name == "SendAsync").WithReturnType<Task<HttpResponseMessage>>()
            .ReturnsLazily((HttpRequestMessage request, CancellationToken _) => Answer(request));
        var result = A.Fake<IHttpClientFactory>();
        _ = A.CallTo(() => result.CreateClient(A<string>._)).ReturnsLazily(() => new HttpClient(_handler, false));
        return result;
    }

    public void Put(string address, object content) => _answers[address] = (HttpStatusCode.OK, JsonSerializer.Serialize(content));

    public void Refuse(string address, HttpStatusCode status) => _answers[address] = (status, "{}");

    public void Dispose() => _handler.Dispose();

    private async Task<HttpResponseMessage> Answer(HttpRequestMessage request)
    {
        var address = request.RequestUri?.PathAndQuery[root.Length..] ?? "";
        if (request.Content is null)
        {
            return Respond(address, (HttpStatusCode.NotFound, "{}"));
        }

        _changes.Enqueue($"{request.Method} {address} {await request.Content.ReadAsStringAsync()}");
        return Respond($"{request.Method} {address}", (HttpStatusCode.OK, "{}"));
    }

    private HttpResponseMessage Respond(string address, (HttpStatusCode Status, string Content) otherwise)
    {
        var known = _answers.Keys.Where(key => address.StartsWith(key, StringComparison.Ordinal)).MaxBy(key => key.Length);
        var (status, content) = known is null ? otherwise : _answers[known];
        return new HttpResponseMessage(status) { Content = new StringContent(content, Encoding.UTF8, "application/json") };
    }
}
