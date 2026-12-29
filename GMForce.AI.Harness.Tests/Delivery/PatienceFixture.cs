using GMForce.AI.Harness.Services.Humans;
using GMForce.AI.Harness.Services.Runs.Delivery;
using GMForce.AI.Harness.Services.Settings;
using GMForce.AI.Harness.Tests.Delivery.Sources;
using GMForce.AI.Harness.Tests.Host;
using Microsoft.Extensions.Time.Testing;

namespace GMForce.AI.Harness.Tests.Delivery;

internal sealed class PatienceFixture
{
    [TestCaseSource(typeof(ThoroughLookSource), nameof(ThoroughLookSource.Cases))]
    public void LookAtEverythingNowAndThen(ThoroughLookData data)
    {
        var clock = new FakeTimeProvider(new DateTimeOffset(2030, 1, 1, 12, 0, 0, TimeSpan.Zero));
        var patience = new Patience(A.Dummy<HumanGate>(), new TestDeploymentSettings(), new HarnessSettings { PollInterval = TimeSpan.FromMinutes(1) }, clock);
        var run = TicketRuns.Estimated(7);
        run.Await("a deployment", clock.GetUtcNow());
        clock.Advance(data.Waited);

        var isDue = patience.IsDueForThoroughLook(run);

        isDue.ShouldEqual(data.Expected);
    }
}
