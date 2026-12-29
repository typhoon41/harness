using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Tests.Changes.Sources;
using GMForce.AI.Harness.Tests.Host;

namespace GMForce.AI.Harness.Tests.Changes;

internal sealed class ChangeSetFixture
{
    private static readonly ChangeRules Rules =
        new(SettingsValues.Example()["Harness:Repository:CommitPattern"] ?? "", ["written by"], [".github/**"]);

    [TestCaseSource(typeof(ChangeSource), nameof(ChangeSource.Cases))]
    public void ListEveryViolation(ChangeData data)
    {
        var violations = data.Change.Violations(Rules, ChangeSets.Reference);

        violations.ShouldEqual(data.Expected);
    }

    /// <remarks>People have reviewed that commit, and pushing without it would need force.</remarks>
    [Test]
    public void RefuseRewrittenHistory()
    {
        var violations = ChangeSets.Rewritten.Violations(Rules, ChangeSets.Reference, ChangeSets.Head);

        violations.ToArray().ShouldEqual(
            [$"The published commit {ChangeSets.Head} is gone from the branch. Restore it and add commits after it."]);
    }

    [Test]
    public void RefuseAnUnconventionalPullRequest()
    {
        var violations = new PullRequestDraft("Button", "Written by a tool").Violations(Rules).ToArray();

        violations.ShouldEqual(
        [
            "The pull request title 'Button' does not follow the commit convention.",
            "The pull request contains the forbidden text 'written by'."
        ]);
    }
}
