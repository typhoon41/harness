using GMForce.AI.Harness.Agents;
using GMForce.AI.Harness.Infrastructure.Logging;
using GMForce.AI.Harness.Infrastructure.Processes;
using Microsoft.Extensions.Logging;

namespace GMForce.AI.Harness.Claude;

public partial class ClaudeClient(
    AgentProcesses processes,
    ClaudeCommandLine commandLine,
    IAgentActivity activity,
    LogContent content,
    SessionLog sessionLog,
    ILogger<ClaudeClient> logger) : IAgentClient
{
    public const string ProviderName = "Claude";

    public string Provider => ProviderName;

    public async Task<AgentOutcome> Run(AgentRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var transcript = await Follow(request, request.Session.Exists, cancellationToken);
            if (request.Session.Exists && transcript.LacksSession)
            {
                LogLostSession(request.Session.Id);
                transcript = await Follow(request, false, cancellationToken);
            }
            return transcript.Outcome();
        }
        catch (TimeoutException exception)
        {
            return new AgentFailure(exception.Message);
        }
    }

    private async Task<ClaudeTranscript> Follow(AgentRequest request, bool resumes, CancellationToken cancellationToken)
    {
        var schema = new AnswerSchema(request.Answer);
        var transcript = new ClaudeTranscript(schema, content);
        LogStart(request.Profile.Name, request.Profile.Model, request.Session.Id, resumes);
        sessionLog.Ask(request.Prompt);
        _ = await processes.Follow(commandLine.For(request, schema, resumes), line =>
        {
            sessionLog.Add(line.Content);
            if (transcript.Add(line.Content) is { } current)
            {
                activity.Report(request.RunId, current);
            }
        }, cancellationToken);
        LogSkills(request.Profile.Name, transcript.LoadedSkills is { Count: > 0 } skills ? string.Join(", ", skills) : "none");
        if (transcript.RefusedTools() is { Count: > 0 } refused)
        {
            LogRefusedTools(request.Profile.Name, string.Join(", ", refused));
        }
        return transcript;
    }

    [LoggerMessage(LogLevel.Information, "{Agent} starts with {Model}, session {SessionId}, resuming: {Resumes}")]
    private partial void LogStart(string agent, string model, Guid sessionId, bool resumes);

    [LoggerMessage(LogLevel.Warning, "Session {SessionId} is gone and starts over")]
    private partial void LogLostSession(Guid sessionId);

    [LoggerMessage(LogLevel.Information, "{Agent} loaded these skills: {Skills}")]
    private partial void LogSkills(string agent, string skills);

    [LoggerMessage(LogLevel.Information, "{Agent} was refused these tools: {Tools}")]
    private partial void LogRefusedTools(string agent, string tools);
}
