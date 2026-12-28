using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Tests.Host;

namespace GMForce.AI.Harness.Tests.Git;

internal sealed class GitWorkspaceFixture
{
    private const string Branch = "agent/7-add-a-button";
    private const string Change = "echo button > button.txt && git add -A && git commit -q -m 'feat: add a button' -m 'AB#7'";
    private readonly RealRepositories _repositories = new();

    private static CancellationToken Cancellation => TestContext.CurrentContext.CancellationToken;

    [OneTimeTearDown]
    public void DeleteRepositories() => _repositories.Dispose();

    [Test]
    public async Task CollectCommitsAndLeftovers()
    {
        var worktree = await _repositories.WorktreeAfter("agent/1", Change, "echo more > 'left over.txt'");

        var changes = await _repositories.Workspace.Collect(worktree, Cancellation);

        changes.ShouldEqual(new ChangeSet(changes.Head, [new Commit(changes.Head, "feat: add a button", "AB#7\n")], ["button.txt"], ["?? left over.txt"]));
    }

    [Test]
    public async Task CollectNothingFromUntouchedWorktree()
    {
        var worktree = await _repositories.WorktreeAfter("agent/2");

        var changes = await _repositories.Workspace.Collect(worktree, Cancellation);

        changes.ShouldEqual(new ChangeSet("", [], [], []));
    }

    [Test]
    public async Task ReportPathsOfRenamedFiles()
    {
        var worktree = await _repositories.WorktreeAfter("agent/3", "git mv README.md moved.md && git commit -q -m 'docs: move'");

        var changes = await _repositories.Workspace.Collect(worktree, Cancellation);

        changes.Paths.ShouldEqual(["README.md", "moved.md"]);
    }

    [Test]
    public async Task PushCheckedCommit()
    {
        var worktree = await _repositories.WorktreeAfter(Branch, Change);
        var changes = await _repositories.Workspace.Collect(worktree, Cancellation);
        _ = await _repositories.Workspace.Execute(worktree, "git commit -q --allow-empty -m 'feat: sneak in later'", Cancellation);

        await _repositories.Workspace.Push(Branch, changes.Head, Cancellation);

        _repositories.RemoteLog(Branch).ShouldEqual(["feat: add a button by Harness", "chore: start by Somebody"]);
    }

    [Test]
    public async Task KnowPublishedBranches()
    {
        var published = await _repositories.Workspace.IsPublished("main", Cancellation);
        var unknown = await _repositories.Workspace.IsPublished("agent/unknown", Cancellation);

        (published, unknown).ShouldEqual((true, false));
    }

    [Test]
    public async Task StartOverAfterRemoval()
    {
        var worktree = await _repositories.WorktreeAfter("agent/4", Change);
        await _repositories.Workspace.Remove(worktree.RunId, "agent/4", Cancellation);

        var again = await _repositories.Workspace.Prepare(worktree.RunId, "agent/4", Cancellation);

        Directory.GetFiles(again.Folder).Select(Path.GetFileName).Order(StringComparer.Ordinal).ToArray().ShouldEqual([".git", "README.md"]);
    }

    [Test]
    public async Task LogCommandWithOutput()
    {
        var worktree = await _repositories.WorktreeAfter("agent/6");

        _ = await _repositories.Workspace.Execute(worktree, "echo built; exit 3", Cancellation);

        _repositories.CommandLog.Messages[^1].ReplaceLineEndings("\n").ShouldEqual("[Command 1/1] sh -c echo built; exit 3 (3)\nbuilt\n");
    }

    [Test]
    public async Task HideEnvironmentFromCommands()
    {
        var worktree = await _repositories.WorktreeAfter("agent/5");
        Environment.SetEnvironmentVariable("Harness__Planted", "secret");

        var result = await _repositories.Workspace.Execute(worktree, "env", Cancellation);

        Assert.That(result.Output, Does.Contain("HARNESS_RUN=").And.Not.Contain("Harness__Planted"));
    }
}
