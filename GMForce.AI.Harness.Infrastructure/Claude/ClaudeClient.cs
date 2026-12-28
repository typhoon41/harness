using GMForce.AI.Harness.Domain.Claude;
using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Infrastructure.Processes;
using Microsoft.Extensions.Logging;

namespace GMForce.AI.Harness.Infrastructure.Claude;

public partial class ClaudeClient(
    AgentProcesses processes,
    ClaudeCommandLine commandLine,
    IRunActivity activity,
    SessionLog sessionLog,
    ILogger<ClaudeClient> logger) : IClaudeClient
{
    public async Task<ClaudeOutcome> Run(ClaudeRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var transcript = await Follow(request, request.Session.Exists, cancellationToken);
            if (request.Session.Exists && transcript.LacksSession)
            {
                LogLostSession(request.Session.Id, request.Worktree.RunId);
                transcript = await Follow(request, false, cancellationToken);
            }
            return transcript.Outcome();
        }
        catch (TimeoutException exception)
        {
            return new ClaudeFailure(exception.Message);
        }
    }

    private async Task<ClaudeTranscript> Follow(ClaudeRequest request, bool resumes, CancellationToken cancellationToken)
    {
        var runId = request.Worktree.RunId;
        var schema = new AnswerSchema(request.Answer);
        var transcript = new ClaudeTranscript(schema);
        LogStart(request.Profile.Model, runId, request.Session.Id, resumes);
        sessionLog.Ask(request.Prompt);
        _ = await processes.Follow(commandLine.For(request, schema, resumes), line =>
        {
            sessionLog.Add(line.Content);
            if (transcript.Add(line.Content) is { } current)
            {
                activity.Report(runId, current);
            }
        }, cancellationToken);
        if (transcript.RefusedTools() is { Count: > 0 } refused)
        {
            LogRefusedTools(runId, string.Join(", ", refused));
        }
        return transcript;
    }

    [LoggerMessage(LogLevel.Information, "Starting {Model} for run {RunId}, session {SessionId}, resuming: {Resumes}")]
    private partial void LogStart(string model, Guid runId, Guid sessionId, bool resumes);

    [LoggerMessage(LogLevel.Warning, "Session {SessionId} of run {RunId} is gone and starts over")]
    private partial void LogLostSession(Guid sessionId, Guid runId);

    [LoggerMessage(LogLevel.Information, "Claude was refused these tools in run {RunId}: {Tools}")]
    private partial void LogRefusedTools(Guid runId, string tools);
}
