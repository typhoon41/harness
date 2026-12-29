using GMForce.AI.Harness.Tests.Delivery.Sources;
using GMForce.AI.Harness.Tests.Host;
using GMForce.AI.Harness.Tests.Runs.Sources;

namespace GMForce.AI.Harness.Tests.Delivery;

/// <summary>How the harness merges what the agents have accepted.</summary>
internal sealed class MergeFixture
{
    [TestCaseSource(typeof(MergeSource), nameof(MergeSource.Cases))]
    public async Task MergeOnlyWhatIsReady(GuardrailData data)
    {
        await using var harness = new RehearsedHarness(DeliverySettings.Deployment);
        data.Arrange(harness);

        await harness.Pass(harness.Handle(Tickets.Flagged));

        (await HandledTicket.Read(harness)).ShouldEqual(data.Expected);
    }

    [Test]
    public async Task HandFailedCheckToCoder()
    {
        await using var harness = new RehearsedHarness(DeliverySettings.Deployment);
        _ = harness.Checks.About(ChangeSets.Head).Returns([CommitChecks.Failed(CommitChecks.Build)]).Once();

        await harness.Pass(harness.Handle(Tickets.Flagged));

        Assert.That(harness.Agent.Implementations()[1].Prompt,
            Does.Contain($"for its commit {ChangeSets.Head}").And.Contain("- Build: Two tests failed. https://builds.example/Build"));
    }

    /// <remarks>The new commits contain other people's work, so what the reviewers saw earlier no longer counts.</remarks>
    [Test]
    public async Task ReviewWholeChangeAfterUpdate()
    {
        await using var harness = new RehearsedHarness(DeliverySettings.Deployment);
        _ = harness.PullRequests.Looked().Returns(PullRequestStatuses.Outdated).Once();
        _ = harness.Workspace.UpdateBegun().Returns(true);

        await harness.Pass(harness.Handle(Tickets.Flagged));

        (harness.Agent.Implementations()[1].Prompt.Contains("The merge of", StringComparison.Ordinal),
            harness.Agent.Reviews()[1].Prompt.Contains($"git diff {ChangeSets.Head}..HEAD", StringComparison.Ordinal)).ShouldEqual((true, false));
    }

    /// <remarks>The harness looks every minute, and one line per look would bury the decisions.</remarks>
    [Test]
    public async Task LogWaitingOnlyOnce()
    {
        await using var harness = new RehearsedHarness(DeliverySettings.Deployment);
        _ = harness.Checks.About(ChangeSets.Head).Returns([CommitChecks.Running(CommitChecks.Build)]).NumberOfTimes(3);

        await harness.Pass(harness.Handle(Tickets.Flagged));

        (await harness.LogLines("decisions")).Where(line => line.Contains("stage=Merging", StringComparison.Ordinal)).ToArray().ShouldEqual(
        [
            $"AB#7 stage=Merging round=1 agent= | harness: wait | instead of: none | because: The run waits for these checks on commit {ChangeSets.Head}: Build",
            $"AB#7 stage=Merging round=1 agent= | harness: the change is merged | instead of: none | because: The change is in the base branch as commit {PullRequestStatuses.MergeCommit}."
        ]);
    }

    [Test]
    public async Task GoOnWaitingAfterRestart()
    {
        await using var harness = new RehearsedHarness(DeliverySettings.Deployment);
        await StopWhileWaiting(harness);
        await using var restarted = harness.Restarted(DeliverySettings.Deployment);
        restarted.Put(Tickets.Flagged);

        await restarted.Pass(restarted.Continue());

        (await HandledTicket.Read(restarted)).ShouldEqual(new HandledTicket("Completed", true, 1, 0, 0, 0) { Merges = 1 });
    }

    /// <remarks>Whoever switches the stage off no longer wants the harness to merge, so the run ends like one that never had the stage.</remarks>
    [Test]
    public async Task LeaveMergeToPersonOnceSwitchedOff()
    {
        await using var harness = new RehearsedHarness(DeliverySettings.Deployment);
        await StopWhileWaiting(harness);
        await using var restarted = harness.Restarted();
        restarted.Put(Tickets.Flagged);

        await restarted.Continue();

        (await HandledTicket.Read(restarted)).ShouldEqual(new HandledTicket("Completed", true, 1, 0, 0, 0) { PullRequestComments = 1 });
    }

    /// <summary>The harness is shut down while the run waits for a check.</summary>
    private static async Task StopWhileWaiting(RehearsedHarness harness)
    {
        using var shutdown = new CancellationTokenSource();
        _ = harness.Checks.About(ChangeSets.Head).Invokes(shutdown.Cancel).Returns([CommitChecks.Running(CommitChecks.Build)]);
        harness.Put(Tickets.Flagged);
        await harness.TakeFlagged();
        await harness.WorkAll(shutdown.Token).ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
    }
}
