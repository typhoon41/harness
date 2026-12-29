using System.Net.Http.Headers;
using GMForce.AI.Harness.Codex;
using GMForce.AI.Harness.Codex.Gateway;
using GMForce.AI.Harness.Tests.Host;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Yarp.ReverseProxy.Forwarder;

namespace GMForce.AI.Harness.Tests.Codex;

/// <summary>The real gateway in a web server of its own, in front of another one that plays OpenAI.</summary>
internal sealed class GatewayHost : IAsyncDisposable
{
    private readonly GatewayPasses _passes = new();
    private readonly HttpClient _codex = new();
    private readonly WebApplication _openAi = Server();
    private readonly WebApplication _harness = Server();
    private OpenAiGateway? _gateway;
    private string _received = "";

    private GatewayHost()
    {
    }

    private static CancellationToken Cancellation => TestContext.CurrentContext.CancellationToken;

    /// <param name="answer">The status OpenAI answers every request with.</param>
    public static async Task<GatewayHost> Start(int answer)
    {
        var result = new GatewayHost();
        _ = result._openAi.MapFallback(async context =>
        {
            using var content = new StreamReader(context.Request.Body);
            result._received = $"{context.Request.Path} {context.Request.Headers.Authorization} {await content.ReadToEndAsync(Cancellation)}";
            context.Response.StatusCode = answer;
        });
        await result._openAi.StartAsync(Cancellation);
        var settings = new CodexSettings
        {
            ApiKey = SettingsValues.Secret,
            ApiUrl = new Uri($"{result._openAi.Urls.Single()}/v1"),
            RunTimeout = TimeSpan.FromMinutes(1)
        };
        result._gateway = new OpenAiGateway(result._harness.Services.GetRequiredService<IHttpForwarder>(), result._passes, settings);
        result._gateway.Map(result._harness);
        await result._harness.StartAsync(Cancellation);
        return result;
    }

    public GatewayPass IssuePass() => _passes.Issue();

    public Task<GatewayReply> Post(string address, GatewayPass pass) => Send(HttpMethod.Post, address, pass);

    public Task<GatewayReply> Get(string address, GatewayPass pass) => Send(HttpMethod.Get, address, pass);

    public async ValueTask DisposeAsync()
    {
        _codex.Dispose();
        await _harness.DisposeAsync();
        _gateway?.Dispose();
        await _openAi.DisposeAsync();
    }

    private async Task<GatewayReply> Send(HttpMethod method, string address, GatewayPass pass)
    {
        using var request = new HttpRequestMessage(method, $"{_harness.Urls.Single()}{address}");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", pass.Password);
        request.Content = new StringContent("a prompt");
        using var response = await _codex.SendAsync(request, Cancellation);
        return new GatewayReply((int)response.StatusCode, _received, pass.IsRefused);
    }

    private static WebApplication Server()
    {
        var builder = WebApplication.CreateSlimBuilder();
        _ = builder.Logging.ClearProviders();
        _ = builder.Services.AddHttpForwarder();
        var result = builder.Build();
        result.Urls.Add("http://127.0.0.1:0");
        return result;
    }
}
