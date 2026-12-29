using System.Diagnostics;

namespace GMForce.AI.Harness.StandIn.GitHub;

/// <summary>The repository behind the played GitHub: a bare one, and a copy in which somebody else works.</summary>
internal sealed class RemoteRepository
{
    public const string Name = "owner/greetings";
    public const string BaseBranch = "main";
    private static readonly string[] Somebody = ["-c", "user.name=Somebody", "-c", "user.email=somebody@example.com"];
    private readonly Lock _changing = new();
    private readonly string _work = Directory.CreateTempSubdirectory("work-").FullName;

    public string Root { get; } = Directory.CreateTempSubdirectory("remote-").FullName;

    private string Folder => Path.Combine(Root, $"{Name}.git");

    public void Create()
    {
        _ = Git("init", "--bare", "--initial-branch", BaseBranch, Folder);
        _ = Git("init", "--initial-branch", BaseBranch, _work);
        Commit("README.md", "# Greetings\n", "chore: start");
    }

    /// <summary>Somebody else adds the file to the base branch.</summary>
    public void Interfere(string file)
    {
        lock (_changing)
        {
            _ = Git("-C", _work, "pull", "--ff-only", Folder, BaseBranch);
            Commit(file, "// Somebody was faster.\n", $"feat: add {file} as well");
        }
    }

    public string[] Branches() => Lines("for-each-ref", "--format=%(refname:short)", "refs/heads");

    public string[] Commits(string branch) => Lines("log", "--format=%s|%b|%an", $"{BaseBranch}..{branch}");

    /// <summary>Oldest first, as GitHub lists them.</summary>
    public string[] Between(string older, string newer) => Lines("log", "--reverse", "--format=%H", $"{older}..{newer}");

    public string TipOf(string branch) => Bare("rev-parse", $"refs/heads/{branch}").Trim();

    public string SubjectOf(string commit) => Bare("log", "--max-count=1", "--format=%s", commit).Trim();

    public bool CanMerge(string branch) => Combine(branch) is not null;

    /// <summary>Squashes the branch into one commit on the base branch. Returns null when there is a conflict.</summary>
    public string? Merge(string branch, string title)
    {
        lock (_changing)
        {
            if (Combine(branch) is not { } tree)
            {
                return null;
            }

            var result = Bare([.. Somebody, "commit-tree", tree, "-p", BaseBranch, "-m", title]).Trim();
            _ = Bare("update-ref", $"refs/heads/{BaseBranch}", result);
            return result;
        }
    }

    /// <summary>The deployment takes a few seconds. Empty while nothing is deployed.</summary>
    public string Deployed() => Bare("rev-list", "--max-count=1", "--before=5 seconds ago", BaseBranch).Trim();

    /// <summary>True when the later commit contains the earlier one.</summary>
    public bool Contains(string later, string earlier) => later.Length > 0 && Succeeds("merge-base", "--is-ancestor", earlier, later);

    public bool HasFile(string commit, string file) => commit.Length > 0 && Succeeds("cat-file", "-e", $"{commit}:{file}");

    private void Commit(string file, string content, string subject)
    {
        File.WriteAllText(Path.Combine(_work, file), content);
        _ = Git("-C", _work, "add", "--all");
        _ = Git(["-C", _work, .. Somebody, "commit", "--message", subject]);
        _ = Git("-C", _work, "push", Folder, BaseBranch);
    }

    /// <summary>The files of the base branch and the branch together. Null when they contradict each other.</summary>
    private string? Combine(string branch)
    {
        var result = Process.RunAndCaptureText("git", ["--git-dir", Folder, "merge-tree", "--write-tree", "--no-messages", BaseBranch, branch]);
        return result.ExitStatus.ExitCode == 0 ? result.StandardOutput.Trim() : null;
    }

    private bool Succeeds(params string[] arguments) =>
        Process.RunAndCaptureText("git", ["--git-dir", Folder, .. arguments]).ExitStatus.ExitCode == 0;

    private string[] Lines(params string[] arguments) => Bare(arguments).Split('\n', StringSplitOptions.RemoveEmptyEntries);

    private string Bare(params string[] arguments) => Git(["--git-dir", Folder, .. arguments]);

    private static string Git(params string[] arguments)
    {
        var result = Process.RunAndCaptureText("git", arguments);
        return result.ExitStatus.ExitCode == 0 ? result.StandardOutput : throw new InvalidOperationException(result.StandardError);
    }
}
