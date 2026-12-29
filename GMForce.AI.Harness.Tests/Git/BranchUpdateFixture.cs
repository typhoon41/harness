using GMForce.AI.Harness.Tests.Host;

namespace GMForce.AI.Harness.Tests.Git;

/// <summary>What happens to a run's branch when other people's work was merged meanwhile.</summary>
internal sealed class BranchUpdateFixture
{
    private const string Change = "echo button > button.txt && git add -A && git commit -q -m 'feat: add a button' -m 'AB#7'";
    private const string Branch = "agent/7-add-a-button";

    private static CancellationToken Cancellation => TestContext.CurrentContext.CancellationToken;

    [Test]
    public async Task MergeOnlyWhatIsMissing()
    {
        using var repositories = new RealRepositories();
        var worktree = await repositories.WorktreeAfter(Branch, Change);

        var hasBegun = await repositories.Workspace.BeginUpdate(worktree, Cancellation);

        hasBegun.ShouldEqual(false);
    }

    /// <remarks>Other people's files must not count as the agent's change, or their work could break a rule for protected paths.</remarks>
    [Test]
    public async Task CollectOnlyOwnFilesAfterMerge()
    {
        using var repositories = new RealRepositories();
        var worktree = await repositories.WorktreeAfter(Branch, Change);
        repositories.ChangeBase("other.txt", "Other\n", "feat: add something else");
        _ = await repositories.Workspace.BeginUpdate(worktree, Cancellation);
        _ = await repositories.Workspace.Execute(worktree, "git commit -q -m 'chore: merge the base branch' -m 'AB#7'", Cancellation);

        var changes = await repositories.Workspace.Collect(worktree, Cancellation);

        (string.Join(", ", changes.Commits.Select(commit => commit.Subject)), string.Join(", ", changes.Paths), changes.Uncommitted.Count)
            .ShouldEqual(("chore: merge the base branch, feat: add a button", "button.txt", 0));
    }

    /// <remarks>The second call is the one after a crash, when the merge is already begun.</remarks>
    [Test]
    public async Task LeaveConflictToAgent()
    {
        using var repositories = new RealRepositories();
        var worktree = await repositories.WorktreeAfter(Branch, "echo Mine > README.md && git commit -q -a -m 'docs: describe it' -m 'AB#7'");
        repositories.ChangeBase("README.md", "Theirs\n", "docs: describe it otherwise");
        _ = await repositories.Workspace.BeginUpdate(worktree, Cancellation);

        var hasBegun = await repositories.Workspace.BeginUpdate(worktree, Cancellation);

        var status = await repositories.Workspace.Execute(worktree, "git status --porcelain", Cancellation);
        (hasBegun, status.Output.Trim()).ShouldEqual((true, "UU README.md"));
    }
}
