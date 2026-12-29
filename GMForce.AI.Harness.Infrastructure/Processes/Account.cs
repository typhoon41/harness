namespace GMForce.AI.Harness.Infrastructure.Processes;

/// <summary>A user that runs commands for the harness.</summary>
/// <param name="Launcher">Put in front of every command to switch to the user. Empty runs it as the harness's own user.</param>
public record Account(string Home, IReadOnlyList<string> Launcher);
