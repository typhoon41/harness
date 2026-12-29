using GMForce.AI.Harness.Domain.Models;
using Microsoft.Extensions.Logging;

namespace GMForce.AI.Harness.Services.Decisions;

/// <summary>What every log line about a run carries, so one search finds the whole run.</summary>
internal static class RunLabels
{
    private static readonly Func<ILogger, string, string, Guid, string, int, IDisposable?> Scope =
        LoggerMessage.DefineScope<string, string, Guid, string, int>("{Log}: {Reference}, run {RunId}, {Stage}, round {Round}");

    /// <param name="log">The log file the lines belong to: a stage or the decisions.</param>
    public static IDisposable? Begin(ILogger logger, TicketRun run, string log) =>
        Scope(logger, log, run.State.Ticket.Reference, run.Id, run.State.Stage, run.State.Round);
}
