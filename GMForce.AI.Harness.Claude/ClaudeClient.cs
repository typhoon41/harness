using GMForce.AI.Harness.Agents;
using GMForce.AI.Harness.Infrastructure.Agents;
using GMForce.AI.Harness.Infrastructure.Logging;
using Microsoft.Extensions.Logging;

namespace GMForce.AI.Harness.Claude;

public partial class ClaudeClient(AgentSessions sessions, ClaudeCommandLine commandLine, LogContent content, ILogger<ClaudeClient> logger) : IAgentClient
{
    public string Provider => ClaudeProvider.ProviderName;

    public async Task<AgentOutcome> Run(AgentRequest request, CancellationToken cancellationToken)
    {
        var transcript = await Follow(request, request.Session.Exists, cancellationToken);
        if (request.Session.Exists && transcript.LacksSession)
        {
            LogLostSession(request.Session.Id);
            transcript = await Follow(request, false, cancellationToken);
        }

        return transcript.Outcome();
    }

    private async Task<ClaudeTranscript> Follow(AgentRequest request, bool resumes, CancellationToken cancellationToken)
    {
        var schema = new AnswerSchema(request.Answer);
        var result = new ClaudeTranscript(schema, content);
        await sessions.Follow(request, commandLine.For(request, schema, resumes), result, resumes, cancellationToken);
        return result;
    }

    [LoggerMessage(LogLevel.Warning, "Session {SessionId} is gone and starts over")]
    private partial void LogLostSession(Guid sessionId);
}
