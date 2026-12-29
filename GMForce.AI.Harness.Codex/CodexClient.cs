using GMForce.AI.Harness.Agents;
using GMForce.AI.Harness.Codex.Gateway;
using GMForce.AI.Harness.Infrastructure.Agents;
using GMForce.AI.Harness.Infrastructure.Logging;
using Microsoft.Extensions.Logging;

namespace GMForce.AI.Harness.Codex;

public partial class CodexClient(
    AgentSessions sessions,
    CodexCommandLine commandLine,
    CodexThreads threads,
    SchemaFiles schemas,
    GatewayPasses passes,
    LogContent content,
    ILogger<CodexClient> logger) : IAgentClient
{
    public string Provider => CodexProvider.ProviderName;

    public async Task<AgentOutcome> Run(AgentRequest request, CancellationToken cancellationToken)
    {
        using var pass = passes.Issue();
        var thread = threads.For(request.Session);
        var transcript = await Follow(request, thread, pass, cancellationToken);
        if (thread.Id is not null && transcript.LacksThread)
        {
            LogLostSession(request.Session.Id);
            thread.Forget();
            transcript = await Follow(request, thread, pass, cancellationToken);
        }

        return transcript.Outcome(pass.IsRefused);
    }

    private async Task<CodexTranscript> Follow(AgentRequest request, CodexThread thread, GatewayPass pass, CancellationToken cancellationToken)
    {
        var schema = new AnswerSchema(request.Answer);
        var result = new CodexTranscript(schema, content.Hiding(pass.Password), request.Profile.Price, thread);
        var command = commandLine.For(request, schemas.Write(request.Answer, schema), thread.Id, pass);
        await sessions.Follow(request, command, result, thread.Id is not null, cancellationToken);
        return result;
    }

    [LoggerMessage(LogLevel.Warning, "Session {SessionId} is gone and starts over")]
    private partial void LogLostSession(Guid sessionId);
}
