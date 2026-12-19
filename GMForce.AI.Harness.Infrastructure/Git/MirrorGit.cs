using System.Diagnostics;
using GMForce.AI.Harness.Infrastructure.Processes;
using GMForce.AI.Harness.Services.Settings;

namespace GMForce.AI.Harness.Infrastructure.Git;

/// <summary>Runs git as the harness in its own mirror. It is the only place where git ever sees the token.</summary>
public class MirrorGit(WorkplaceSettings workplace, HarnessSettings settings, GitCredential credential)
{
    // Objects come from generated work, so they are checked, and nothing planted in a repository may run here.
    private static readonly string[] Precautions =
    [
        "-c", "core.hooksPath=/dev/null", "-c", "fetch.fsckObjects=true", "-c", "http.followRedirects=false",
        "-c", "protocol.ext.allow=never", "-c", "core.fsmonitor=false"
    ];

    public string Folder { get; } = Path.Combine(workplace.SharedFolder, "mirror.git");

    public Uri Remote { get; } = settings.Repository.Url ?? throw new InvalidOperationException("The repository has no address.");

    public async Task<string> Run(IReadOnlyList<string> arguments, CancellationToken cancellationToken)
    {
        var outcome = await Try(arguments, cancellationToken);
        return outcome.Succeeded
            ? outcome.Output
            : throw new InvalidOperationException($"git {arguments[0]} ended with {outcome.ExitCode}: {outcome.Output}");
    }

    public async Task<ProcessOutcome> Try(IReadOnlyList<string> arguments, CancellationToken cancellationToken)
    {
        var startInfo = new ProcessStartInfo("git", [.. Precautions, "--git-dir", Folder, .. arguments])
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true
        };
        startInfo.Environment["GIT_TERMINAL_PROMPT"] = "0";
        foreach (var (name, value) in credential.Variables(Remote))
        {
            startInfo.Environment[name] = value;
        }
        using var deadline = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        deadline.CancelAfter(workplace.CommandTimeout);
        var result = await Process.RunAndCaptureTextAsync(startInfo, deadline.Token);
        cancellationToken.ThrowIfCancellationRequested();
        return result.ExitStatus.Canceled
            ? throw new TimeoutException($"git {arguments[0]} did not finish within {workplace.CommandTimeout}.")
            : new ProcessOutcome(result.ExitStatus.ExitCode,
                result.ExitStatus.ExitCode == 0 ? result.StandardOutput : result.StandardError);
    }
}
