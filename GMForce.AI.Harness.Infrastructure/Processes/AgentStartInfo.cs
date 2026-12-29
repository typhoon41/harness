using System.Diagnostics;
using GMForce.AI.Harness.Services.Settings;

namespace GMForce.AI.Harness.Infrastructure.Processes;

/// <summary>Starts a command as the agent, with an environment built from nothing so that no secret of the harness leaks into it.</summary>
public class AgentStartInfo(WorkplaceSettings settings, HarnessSettings harness)
{
    public const string RunVariable = "HARNESS_RUN";

    // Build servers outlive the command that started them and would keep files of a removed worktree open.
    private static readonly Dictionary<string, string> Fixed = new()
    {
        ["CI"] = "true",
        ["DOTNET_CLI_USE_MSBUILD_SERVER"] = "0",
        ["GIT_TERMINAL_PROMPT"] = "0",
        ["MSBUILDDISABLENODEREUSE"] = "1",
        ["UseSharedCompilation"] = "false"
    };

    public ProcessStartInfo For(AgentCommand command)
    {
        var account = command.Account ?? settings.Agent();
        string[] words = [.. account.Launcher, .. command.Words];
        var result = new ProcessStartInfo(words[0], words[1..])
        {
            WorkingDirectory = command.Folder,
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true
        };
        Fill(result.Environment, command, account);
        return result;
    }

    private void Fill(IDictionary<string, string?> environment, AgentCommand command, Account account)
    {
        var allowed = settings.Variables().Where(environment.ContainsKey).ToDictionary(name => name, name => environment[name]);
        environment.Clear();
        foreach (var (name, value) in allowed)
        {
            environment[name] = value;
        }
        environment["HOME"] = account.Home;
        environment[RunVariable] = command.Mark.ToString("N");
        environment["GIT_AUTHOR_NAME"] = environment["GIT_COMMITTER_NAME"] = harness.Repository.AuthorName;
        environment["GIT_AUTHOR_EMAIL"] = environment["GIT_COMMITTER_EMAIL"] = harness.Repository.AuthorEmail;
        foreach (var (name, value) in Fixed.Concat(command.Variables))
        {
            environment[name] = value;
        }
    }
}
