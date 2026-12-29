using Microsoft.Extensions.Logging;

namespace GMForce.AI.Harness.Infrastructure.Logging;

/// <summary>Logs whole sessions, like the agent's program shows them in a terminal. The settings raise only this class to its level, Debug.</summary>
public partial class SessionLog(LogContent content, ILogger<SessionLog> logger)
{
    public void Add(params IEnumerable<SessionEntry> entries)
    {
        foreach (var entry in entries)
        {
            foreach (var part in content.Parts(entry.Content))
            {
                LogEntry(entry.Kind, part.Number, part.Count, part.Text);
            }
        }
    }

    [LoggerMessage(LogLevel.Debug, "[{Kind} {Part}/{Parts}] {Content}")]
    private partial void LogEntry(string kind, int part, int parts, string content);
}
