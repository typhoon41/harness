using System.Diagnostics;

namespace GMForce.AI.Harness.Tests.Git;

/// <summary>The POSIX shell every git installation has. On Windows it is not on the path, where "bash" can also mean WSL.</summary>
internal static class GitShell
{
    private const string PathVariable = "PATH";

    public static string Command { get; } = Locate();

    private static string Locate()
    {
        if (OperatingSystem.IsWindows())
        {
            var programs = Process.RunAndCaptureText("git", ["--exec-path"]).StandardOutput.Trim();
            var tools = Path.GetFullPath(Path.Combine(programs, "..", "..", "..", "usr", "bin"));
            Environment.SetEnvironmentVariable(PathVariable, $"{Environment.GetEnvironmentVariable(PathVariable)};{tools}");
        }
        return "sh -c";
    }
}
