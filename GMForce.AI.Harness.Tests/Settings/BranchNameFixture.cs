using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Services.Settings;
using GMForce.AI.Harness.Tests.Host;
using GMForce.AI.Harness.Tests.Settings.Sources;

namespace GMForce.AI.Harness.Tests.Settings;

internal sealed class BranchNameFixture
{
    [TestCaseSource(typeof(BranchNameSource), nameof(BranchNameSource.Cases))]
    public void FollowPattern(BranchNameData data)
    {
        var settings = new RepositorySettings { BranchPattern = "agent/{id}-{title}" };

        var branch = settings.BranchFor(new TicketIdentity("7", "AB#7", data.Title, new Uri("https://boards.example/7")));

        branch.ShouldEqual(data.Expected);
    }
}
