using System.Net;
using GMForce.AI.Harness.Infrastructure.Agents;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Yarp.ReverseProxy.Forwarder;

namespace GMForce.AI.Harness.Codex.Gateway;

/// <summary>
/// Passes the requests of running sessions on to OpenAI and adds the key. An agent can read everything the processes of its user know, so
/// the key must never reach one of them.
/// </summary>
public sealed class OpenAiGateway(IHttpForwarder forwarder, GatewayPasses passes, CodexSettings settings) : IAgentEndpoint, IDisposable
{
    public const string Prefix = "/openai/v1";
    private const string Responses = $"{Prefix}/responses";
    private readonly string _address = settings.ApiUrl.AbsoluteUri.TrimEnd('/');
    private readonly KeyTransformer _transformer = new(settings.ApiKey);
    private readonly ForwarderRequestConfig _limits = new() { ActivityTimeout = settings.RunTimeout };
    private readonly HttpMessageInvoker _client = new(new SocketsHttpHandler
    {
        AllowAutoRedirect = false,
        AutomaticDecompression = DecompressionMethods.None,
        UseCookies = false
    });

    public void Map(IEndpointRouteBuilder routes)
    {
        _ = routes.MapPost(Responses, Forward);
        _ = routes.MapPost($"{Responses}/compact", Forward);
        // Codex asks for a WebSocket first. Only this answer makes it go on with ordinary requests at once.
        _ = routes.MapGet(Responses, () => Results.StatusCode(StatusCodes.Status426UpgradeRequired));
    }

    public void Dispose() => _client.Dispose();

    private async Task Forward(HttpContext context)
    {
        if (passes.Find(context.Request.Headers.Authorization.ToString()) is not { } pass)
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return;
        }

        _ = await forwarder.SendAsync(context, _address, _client, _limits, _transformer, context.RequestAborted);
        pass.Note(context.Response.StatusCode);
    }
}
