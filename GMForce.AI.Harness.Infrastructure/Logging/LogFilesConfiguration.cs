using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using Serilog;
using Serilog.Configuration;
using Serilog.Events;

namespace GMForce.AI.Harness.Infrastructure.Logging;

/// <summary>A sink for the settings, which find it by the name of its method.</summary>
public static class LogFilesConfiguration
{
    private const string LogLabel = "Log";

    /// <summary>Writes each line that belongs to a stage, or to the decisions, to the daily file of that log. A new stage needs no setting.</summary>
    [SuppressMessage("Globalization", "CA1308:Normalize strings to uppercase", Justification = "The other log files are named in lower case.")]
    public static LoggerConfiguration LogFiles(
        this LoggerSinkConfiguration sinks,
        string folder,
        string outputTemplate,
        LogEventLevel restrictedToMinimumLevel = LogEventLevel.Information)
    {
        ArgumentNullException.ThrowIfNull(sinks);
        return sinks.Map<string>(LogLabel, (log, file) => file.File(
            Path.Combine(folder, $"{log.ToLowerInvariant()}-.log"),
            outputTemplate: outputTemplate,
            formatProvider: CultureInfo.InvariantCulture,
            rollingInterval: RollingInterval.Day,
            shared: true), restrictedToMinimumLevel: restrictedToMinimumLevel);
    }
}
