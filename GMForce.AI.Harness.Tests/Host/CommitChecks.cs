using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.Tests.Host;

/// <summary>What the build server can report about a commit.</summary>
internal static class CommitChecks
{
    /// <summary>Has to be green before a merge.</summary>
    public const string Build = "Build";

    /// <summary>Is green once the commit is on the test environment.</summary>
    public const string Deployment = "Deploy to test";

    public static CommitCheck Succeeded(string name) => new(name, true, true, false, "Fine.", $"https://builds.example/{name}");

    public static CommitCheck Failed(string name) => new(name, true, false, true, "Two tests failed.", $"https://builds.example/{name}");

    public static CommitCheck Running(string name) => new(name, false, false, false, "", $"https://builds.example/{name}");
}
