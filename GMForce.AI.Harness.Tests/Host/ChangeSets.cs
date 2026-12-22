using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.Tests.Host;

internal static class ChangeSets
{
    public const string Reference = "AB#7";

    public static ChangeSet Valid => new("head", [new Commit("1234567890", "feat: add a button", $"Why.\n\n{Reference}")], ["src/button.ts"], []);

    public static ChangeSet Empty => new("", [], [], []);

    public static ChangeSet Protected => Valid with { Paths = [".github/workflows/build.yml"] };

    /// <summary>The branch starts with the ticket's id, so the commit mentions the right ticket.</summary>
    public static ChangeSet ValidFor(Worktree worktree) => Valid with
    {
        Commits = [new Commit("1234567890", "feat: add a button", $"AB#{worktree.Branch.Split('/', '-')[1]}")]
    };

    public static ChangeSet Committed(string subject, string body) => Valid with { Commits = [new Commit("1234567890", subject, body)] };
}
