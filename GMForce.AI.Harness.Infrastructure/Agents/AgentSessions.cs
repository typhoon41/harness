using GMForce.AI.Harness.Agents;
using GMForce.AI.Harness.Infrastructure.Logging;
using GMForce.AI.Harness.Infrastructure.Processes;
using Microsoft.Extensions.Logging;

namespace GMForce.AI.Harness.Infrastructure.Agents;

/// <summary>Runs an agent's program and follows what it prints: into the transcript, the log and the status page.</summary>
public partial class AgentSessions(AgentProcesses processes, IAgentActivity activity, SessionLog sessionLog, ILogger<AgentSessions> logger)
{
    /// <param name="resumes">False when the session is a new one.</param>
    public async Task Follow(AgentRequest request, AgentCommand command, IAgentTranscript transcript, bool resumes, CancellationToken cancellationToken)
    {
        var agent = request.Profile.Name;
        LogStart(agent, request.Profile.Model, request.Session.Id, resumes);
        sessionLog.Add(SessionEntry.Prompt(request.Prompt));
        _ = await processes.Follow(command, line =>
        {
            sessionLog.Add(transcript.Read(line.Content));
            if (transcript.Add(line.Content) is { } current)
            {
                activity.Report(request.RunId, current);
            }
        }, cancellationToken);
        LogSkills(agent, transcript.LoadedSkills is { Count: > 0 } skills ? string.Join(", ", skills) : "none");
        if (transcript.RefusedTools is { Count: > 0 } refused)
        {
            LogRefusedTools(agent, string.Join(", ", refused));
        }
    }

    [LoggerMessage(LogLevel.Information, "{Agent} starts with {Model}, session {SessionId}, resuming: {Resumes}")]
    private partial void LogStart(string agent, string model, Guid sessionId, bool resumes);

    [LoggerMessage(LogLevel.Information, "{Agent} loaded these skills: {Skills}")]
    private partial void LogSkills(string agent, string skills);

    [LoggerMessage(LogLevel.Information, "{Agent} was refused these tools: {Tools}")]
    private partial void LogRefusedTools(string agent, string tools);
}
