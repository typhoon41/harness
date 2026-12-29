using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Tests.Delivery.Sources;
using GMForce.AI.Harness.Tests.Host;
using GMForce.AI.Harness.Tests.Runs.Sources;

namespace GMForce.AI.Harness.Tests.Delivery;

/// <summary>How a run finds out that its merged change is on the test environment.</summary>
internal sealed class TestDeploymentFixture
{
    [TestCaseSource(typeof(DeploymentSource), nameof(DeploymentSource.Cases))]
    public async Task WaitForDeployment(GuardrailData data)
    {
        await using var harness = new RehearsedHarness(DeliverySettings.Deployment);
        data.Arrange(harness);

        await harness.Pass(harness.Handle(Tickets.Flagged));

        (await HandledTicket.Read(harness)).ShouldEqual(data.Expected);
    }

    /// <remarks>The harness may have been paused for hours before its first look, while others went on merging.</remarks>
    [Test]
    public async Task FindHiddenDeploymentAtFirstLook()
    {
        await using var harness = new RehearsedHarness(DeliverySettings.Deployment);
        DeploymentSource.HideDeployedCommit(harness);

        await harness.Pass(harness.Handle(Tickets.Flagged));

        Assert.That(await harness.LogLines("decisions"), Has.None.Contain("The run waits for"));
    }

    /// <remarks>A failure is known at once, unlike a build server that says nothing.</remarks>
    [Test]
    public async Task ShowWhyDeploymentFailed()
    {
        await using var harness = new RehearsedHarness(DeliverySettings.Deployment);
        _ = harness.Checks.About(PullRequestStatuses.MergeCommit).Returns([CommitChecks.Failed(CommitChecks.Deployment)]);

        await harness.Pass(harness.Handle(Tickets.Flagged));

        Assert.That(harness.PullRequests.Comments().Single(), Does.Contain(
            "The deployment to the test environment failed: Deploy to test https://builds.example/Deploy to test\n\nTwo tests failed."));
    }

    /// <remarks>Nobody can take the merge back by approving nothing, so the ticket's flag no longer matters.</remarks>
    [Test]
    public async Task LookAgainAfterApproval()
    {
        await using var harness = new RehearsedHarness(DeliverySettings.Deployment);
        _ = harness.Checks.About(PullRequestStatuses.MergeCommit).Returns([CommitChecks.Failed(CommitChecks.Deployment)]).Once();
        await harness.Pass(harness.Handle(Tickets.Flagged));
        harness.Put(Tickets.Unflagged);
        harness.PullRequests.Answer(new Remark(SettingsValues.Owner, "/approve"));

        await harness.Continue();

        (await HandledTicket.Read(harness)).ShouldEqual(HandledTicket.Merged with { IsFlagged = false, Comments = 2, PullRequestComments = 1 });
    }
}
