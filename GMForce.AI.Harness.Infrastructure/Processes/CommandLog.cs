using System.Globalization;
using GMForce.AI.Harness.Infrastructure.Logging;
using Microsoft.Extensions.Logging;

namespace GMForce.AI.Harness.Infrastructure.Processes;

/// <summary>Logs the commands the harness runs as the agent, with all of their output. The settings raise only this class to its level, Debug.</summary>
public partial class CommandLog(LogContent content, ILogger<CommandLog> logger)
{
    /// <param name="exitCode">Null when the command was stopped before its end.</param>
    public void Add(AgentCommand command, int? exitCode, string output)
    {
        var words = content.Hide(string.Join(" ", command.Words));
        var end = exitCode?.ToString(CultureInfo.InvariantCulture) ?? "stopped";
        foreach (var part in content.Parts(output))
        {
            LogCommand(words, end, part.Number, part.Count, part.Text);
        }
    }

    [LoggerMessage(LogLevel.Debug, "[Command {Part}/{Parts}] {Command} ({ExitCode})\n{Content}")]
    private partial void LogCommand(string command, string exitCode, int part, int parts, string content);
}
