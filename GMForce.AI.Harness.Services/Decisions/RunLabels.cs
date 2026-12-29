using GMForce.AI.Harness.Domain.Models;
using Microsoft.Extensions.Logging;

namespace GMForce.AI.Harness.Services.Decisions;

/// <summary>What every log line about a run carries, so one search finds the whole run.</summary>
internal static class RunLabels
{
    private static readonly Func<ILogger, string, string, Guid, string, int, IDisposable?> RunScope =
        LoggerMessage.DefineScope<string, string, Guid, string, int>("{Log}: {Reference}, run {RunId}, {Stage}, round {Round}");

    private static readonly Func<ILogger, string, string, string, IDisposable?> TicketScope =
        LoggerMessage.DefineScope<string, string, string>("{Log}: {Reference}, {Stage}");

    private static readonly Func<ILogger, string, string, IDisposable?> StageScope = LoggerMessage.DefineScope<string, string>("{Log}: {Stage}");

    /// <param name="log">The log file the lines belong to: a stage or the decisions.</param>
    public static IDisposable? Begin(ILogger logger, TicketRun run, string log) =>
        RunScope(logger, log, run.State.Ticket.Reference, run.Id, run.State.Stage, run.State.Round);

    /// <summary>For a ticket that has no run.</summary>
    public static IDisposable? Begin(ILogger logger, TicketIdentity ticket, string stage, string log) =>
        TicketScope(logger, log, ticket.Reference, stage);

    /// <summary>For work that belongs to no single ticket.</summary>
    public static IDisposable? Begin(ILogger logger, string stage, string log) => StageScope(logger, log, stage);
}
