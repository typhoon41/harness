using System.Text.RegularExpressions;

namespace GMForce.AI.Harness.Tests.Host;

/// <summary>Reads the log files back, without what differs in every test: the time and the run's id.</summary>
internal static partial class LogFiles
{
    public static async Task<string[]> LogLines(this RehearsedHarness harness, string log)
    {
        var file = Directory.GetFiles(harness.LogFolder, $"{log}-*.log").Single();
        await using var stream = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        using var reader = new StreamReader(stream);
        var text = await reader.ReadToEndAsync(TestContext.CurrentContext.CancellationToken);
        return [.. text.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Select(line => Varying.Replace(line, ""))];
    }

    [GeneratedRegex(@"^\[[^\]]+\] |run=[0-9a-f-]{36} ")]
    private static partial Regex Varying { get; }
}
