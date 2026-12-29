using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Tests.Host;

namespace GMForce.AI.Harness.Tests.Delivery;

/// <summary>The other way to the test environment, where a person has the last word on every merge.</summary>
internal sealed class HumanMergeFixture
{
    private static HandledTicket Answered => HandledTicket.Published with { Comments = 2 };

    [Test]
    public async Task WaitForPerson()
    {
        await using var harness = await WithAcceptedChange();

        (await HandledTicket.Read(harness)).ShouldEqual(HandledTicket.Asked);
    }

    [Test]
    public async Task GoOnAfterMergeByPerson()
    {
        await using var harness = await WithAcceptedChange();
        _ = harness.PullRequests.Looked().Returns(PullRequestStatuses.Merged);

        await harness.Continue();

        (await HandledTicket.Read(harness)).ShouldEqual(Answered);
    }

    [Test]
    public async Task MergeAfterApproval()
    {
        await using var harness = await WithAcceptedChange();
        harness.PullRequests.Answer(new Remark(SettingsValues.Owner, "/approve"));

        await harness.Continue();

        (await HandledTicket.Read(harness)).ShouldEqual(Answered with { Merges = 1 });
    }

    [Test]
    public async Task AskAgainAfterWantedChanges()
    {
        await using var harness = await WithAcceptedChange();
        harness.PullRequests.Answer(new Remark(SettingsValues.Owner, "/request-changes Use red."));

        await harness.Continue();

        (await HandledTicket.Read(harness)).ShouldEqual(
            HandledTicket.Asked with { Comments = 2, PullRequestComments = 2, Implementations = 2, Pushes = 2, Reviews = 2 });
    }

    [Test]
    public async Task EndWithClosedPullRequest()
    {
        await using var harness = await WithAcceptedChange();
        _ = harness.PullRequests.Looked().Returns(PullRequestStatuses.Closed);

        await harness.Continue();

        (await HandledTicket.Read(harness)).ShouldEqual(HandledTicket.Asked with { Status = "Cancelled" });
    }

    private static async Task<RehearsedHarness> WithAcceptedChange()
    {
        var result = new RehearsedHarness(DeliverySettings.MergedByPerson);
        await result.Handle(Tickets.Flagged);
        return result;
    }
}
