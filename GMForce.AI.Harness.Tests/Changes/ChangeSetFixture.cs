using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Tests.Changes.Sources;
using GMForce.AI.Harness.Tests.Host;
using Microsoft.Extensions.Configuration;

namespace GMForce.AI.Harness.Tests.Changes;

public class ChangeSetFixture
{
    private static readonly ChangeRules Rules =
        new(SettingsValues.Example()["Harness:Repository:CommitPattern"] ?? "", ["written by"], [".github/**"]);

    [TestCaseSource(typeof(ChangeSource), nameof(ChangeSource.Cases))]
    public void ListEveryViolation(ChangeData data)
    {
        var violations = data.Change.Violations(Rules, ChangeSets.Reference);

        violations.ShouldEqual(data.Expected);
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
