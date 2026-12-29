using GMForce.AI.Harness.Tests.Host;

namespace GMForce.AI.Harness.Tests.Delivery;

internal sealed class ProductionNoticeFixture
{
    /// <remarks>The comments are delivered in the order of their time, so the clock must not stand still between them.</remarks>
    [Test]
    public async Task CallPeopleByName()
    {
        await using var harness = new RehearsedHarness(DeliverySettings.Everything);
        harness.Clock.AutoAdvanceAmount = TimeSpan.FromMilliseconds(1);

        await harness.Handle(Tickets.Flagged);

        harness.PullRequests.Comments().Concat(harness.Tickets.Comments()).Select(comment => comment.Split('.')[0]).ToArray().ShouldEqual(
        [
            $"@{SettingsValues.Owner}: **This is ready for production",
            "The change for this ticket is merged: https://example",
            "owner: **This is ready for production"
        ]);
    }
}
