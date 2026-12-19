using System.Diagnostics;

namespace GMForce.AI.Harness.StandIn.GitHub;

/// <summary>The repository behind the played GitHub: a bare one with a single commit.</summary>
internal sealed class RemoteRepository
{
    public const string Name = "owner/greetings";
    public const string BaseBranch = "main";

    public string Root { get; } = Directory.CreateTempSubdirectory("remote-").FullName;

    private string Folder => Path.Combine(Root, $"{Name}.git");

    public void Create()
    {
        var work = Directory.CreateTempSubdirectory("work-").FullName;
        File.WriteAllText(Path.Combine(work, "README.md"), "# Greetings\n");
        _ = Git("init", "--bare", "--initial-branch", BaseBranch, Folder);
        _ = Git("init", "--initial-branch", BaseBranch, work);
        _ = Git("-C", work, "add", "--all");
        _ = Git("-C", work, "-c", "user.name=Somebody", "-c", "user.email=somebody@example.com", "commit", "--message", "chore: start");
        _ = Git("-C", work, "push", Folder, BaseBranch);
    }

    public string[] Branches() =>
        Git("--git-dir", Folder, "for-each-ref", "--format=%(refname:short)", "refs/heads").Split('\n', StringSplitOptions.RemoveEmptyEntries);

    public string[] Commits(string branch) =>
        Git("--git-dir", Folder, "log", "--format=%s|%b|%an", $"{BaseBranch}..{branch}").Split('\n', StringSplitOptions.RemoveEmptyEntries);

    private static string Git(params string[] arguments)
    {
        var result = Process.RunAndCaptureText("git", arguments);
        return result.ExitStatus.ExitCode == 0 ? result.StandardOutput : throw new InvalidOperationException(result.StandardError);
    }
}
