using GMForce.AI.Harness.Services.Settings;

namespace GMForce.AI.Harness.Infrastructure.Processes;

/// <summary>Where the harness and the agent keep their files, and how the harness starts something as the agent.</summary>
public class WorkplaceSettings
{
    public const string Section = $"{HarnessSettings.Section}:Workplace";

    /// <summary>Only the harness may read this folder.</summary>
    public string PrivateFolder { get; init; } = "";

    /// <summary>The harness writes here and the agent only reads.</summary>
    public string SharedFolder { get; init; } = "";

    public string AgentFolder { get; init; } = "";

    public string AgentHome { get; init; } = "";

    /// <summary>Put in front of every command of the agent to switch to its user. Empty runs commands as the harness's own user.</summary>
    public string AgentLauncher { get; init; } = "";

    public string ReaderHome { get; init; } = "";

    /// <summary>The same for the user that can read the agent's files but change none of them.</summary>
    public string ReaderLauncher { get; init; } = "";

    /// <summary>Kills everything a run has started. Empty kills only the process tree the harness knows about.</summary>
    public string StopCommand { get; init; } = "";

    /// <summary>Names of the harness's environment variables the agent may see. Everything else is withheld.</summary>
    public string AgentVariables { get; init; } = "";

    public string Shell { get; init; } = "";

    public TimeSpan CommandTimeout { get; init; }

    public Account Agent() => new(AgentHome, Split(AgentLauncher));

    public Account Reader() => new(ReaderHome, Split(ReaderLauncher));

    public IReadOnlyList<string> Variables() => Split(AgentVariables);

    private static string[] Split(string words) =>
        words.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
}
