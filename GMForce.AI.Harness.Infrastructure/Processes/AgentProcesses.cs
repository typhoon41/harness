using System.Diagnostics;
using System.Text;

namespace GMForce.AI.Harness.Infrastructure.Processes;

/// <summary>Runs commands as the agent. Whatever ends a command, a timeout included, nothing it started is left running.</summary>
public class AgentProcesses(AgentStartInfo startInfo, WorkplaceSettings settings, CommandLog commandLog, TimeProvider clock)
{
    public async Task<ProcessOutcome> Capture(AgentCommand command, CancellationToken cancellationToken)
    {
        var output = new StringBuilder();
        int? exitCode = null;
        try
        {
            var ended = await Follow(command, line => output.AppendLine(line.Content), cancellationToken);
            exitCode = ended;
            return new ProcessOutcome(ended, output.ToString());
        }
        finally
        {
            commandLog.Add(command, exitCode, output.ToString());
        }
    }

    /// <summary>Hands over each line of the output as it arrives and returns the exit code.</summary>
    public Task<int> Follow(AgentCommand command, Action<ProcessOutputLine> receive, CancellationToken cancellationToken) =>
        Run(command, async (process, token) =>
        {
            await foreach (var line in process.ReadAllLinesAsync(token))
            {
                receive(line);
            }
        }, cancellationToken);

    /// <summary>Copies the raw output, for content that is not text.</summary>
    public Task<int> Copy(AgentCommand command, Stream destination, CancellationToken cancellationToken) =>
        Run(command, (process, token) => Task.WhenAll(
            process.StandardOutput.BaseStream.CopyToAsync(destination, token),
            process.StandardError.ReadToEndAsync(token)), cancellationToken);

    private async Task<int> Run(AgentCommand command, Func<Process, CancellationToken, Task> read, CancellationToken cancellationToken)
    {
        var timeout = command.Timeout ?? settings.CommandTimeout;
        using var deadline = new CancellationTokenSource(timeout, clock);
        using var either = CancellationTokenSource.CreateLinkedTokenSource(deadline.Token, cancellationToken);
        using var process = Process.Start(startInfo.For(command))
            ?? throw new InvalidOperationException($"'{command.Words[0]}' did not start.");
        try
        {
            await Task.WhenAll(Write(process, command.Input, either.Token), read(process, either.Token));
            await process.WaitForExitAsync(either.Token);
            return process.ExitCode;
        }
        catch (OperationCanceledException) when (deadline.IsCancellationRequested && !cancellationToken.IsCancellationRequested)
        {
            throw new TimeoutException($"'{command.Words[0]}' did not finish within {timeout}.");
        }
        finally
        {
            await Stop(process, command);
        }
    }

    private static async Task Write(Process process, string input, CancellationToken cancellationToken)
    {
        try
        {
            await process.StandardInput.WriteAsync(input.AsMemory(), cancellationToken);
            process.StandardInput.Close();
        }
        catch (IOException)
        {
            // The process ended without reading its input. Its exit code says why.
        }
    }

    private async Task Stop(Process process, AgentCommand command)
    {
        if (settings.StopCommand.Length > 0)
        {
            // It gets a mark of its own, or it would stop itself. Only the same user can stop what the command has started.
            var mark = command.Mark.ToString("N");
            var stop = startInfo.For(new AgentCommand(Guid.NewGuid(), settings.AgentFolder, [settings.StopCommand, mark]) { Account = command.Account });
            stop.RedirectStandardInput = false;
            var result = await Process.RunAndCaptureTextAsync(stop);
            if (result.ExitStatus.ExitCode != 0)
            {
                throw new InvalidOperationException($"Processes with the mark {mark} are still running: {result.StandardError}");
            }
        }
        else if (!process.HasExited)
        {
            process.Kill(entireProcessTree: true);
        }
        await process.WaitForExitAsync(CancellationToken.None);
    }
}
