using GMForce.AI.Harness.Infrastructure.Logging;
using Microsoft.Extensions.Logging;

namespace GMForce.AI.Harness.Infrastructure.Claude;

/// <summary>Logs a whole session, like Claude Code shows it in a terminal. The settings raise only this class to its level, Debug.</summary>
public partial class SessionLog(LogContent content, ILogger<SessionLog> logger)
{
    public void Ask(string prompt) => Write(SessionEntry.Prompt(prompt));

    public void Add(string line)
    {
        foreach (var entry in SessionEntry.ReadFrom(line))
        {
            Write(entry);
        }
    }

    private void Write(SessionEntry entry)
    {
        foreach (var part in content.Parts(entry.Content))
        {
            LogEntry(entry.Kind, part.Number, part.Count, part.Text);
        }
    }

    [LoggerMessage(LogLevel.Debug, "[{Kind} {Part}/{Parts}] {Content}")]
    private partial void LogEntry(string kind, int part, int parts, string content);
}
