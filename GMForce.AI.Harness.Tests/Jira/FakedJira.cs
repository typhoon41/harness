using System.Collections.Concurrent;
using System.Net;
using System.Text;
using System.Text.Json;
using GMForce.AI.Harness.Infrastructure.Jira;

namespace GMForce.AI.Harness.Tests.Jira;

/// <summary>A Jira site that answers by the start of the address, longest match first, and with 404 to everything else.</summary>
internal sealed class FakedJira : IDisposable
{
    private const string Root = "/rest/api/3/";
    private readonly Dictionary<string, HttpResponseMessage> _answers = [];
    private readonly ConcurrentQueue<string> _changes = new();
    private readonly HttpMessageHandler _handler = A.Fake<HttpMessageHandler>();

    public FakedJira()
    {
        _ = A.CallTo(_handler).Where(call => call.Method.Name == "SendAsync").WithReturnType<Task<HttpResponseMessage>>()
            .ReturnsLazily((HttpRequestMessage request, CancellationToken _) => Answer(request));
        Put("myself", new { });
        Put("issue/PROJ-7/comment", new { total = 0, comments = Array.Empty<object>() });
    }

    /// <summary>Everything the harness changed, as method, address and body.</summary>
    public string[] Changes => [.. _changes];

    public JiraTicketSource Tickets()
    {
        var clients = A.Fake<IHttpClientFactory>();
        _ = A.CallTo(() => clients.CreateClient(A<string>._)).ReturnsLazily(() => new HttpClient(_handler, false));
        var client = new JiraClient(clients, Issues.Settings, Issues.Tickets);
        return new JiraTicketSource(client, new IssueComments(client), Issues.Settings, Issues.Tickets);
    }

    public void Put(string address, object content) => _answers[address] = new HttpResponseMessage(HttpStatusCode.OK)
    {
        Content = new StringContent(JsonSerializer.Serialize(content), Encoding.UTF8, "application/json")
    };

    public void RefuseToken() => _answers["myself"] = new HttpResponseMessage(HttpStatusCode.Unauthorized);

    public void Dispose()
    {
        foreach (var answer in _answers.Values)
        {
            answer.Dispose();
        }
        _handler.Dispose();
    }

    private async Task<HttpResponseMessage> Answer(HttpRequestMessage request)
    {
        var address = request.RequestUri?.PathAndQuery[Root.Length..] ?? "";
        if (request.Content is not null)
        {
            _changes.Enqueue($"{request.Method} {address} {await request.Content.ReadAsStringAsync()}");
            return new HttpResponseMessage(HttpStatusCode.NoContent);
        }
        var known = _answers.Keys.Where(key => address.StartsWith(key, StringComparison.Ordinal)).MaxBy(key => key.Length);
        return known is null ? new HttpResponseMessage(HttpStatusCode.NotFound) : await Copy(_answers[known]);
    }

    /// <summary>The client disposes what it gets, and a test may ask twice.</summary>
    private static async Task<HttpResponseMessage> Copy(HttpResponseMessage answer) => new(answer.StatusCode)
    {
        Content = new StringContent(await answer.Content.ReadAsStringAsync(), Encoding.UTF8, "application/json")
    };
}
