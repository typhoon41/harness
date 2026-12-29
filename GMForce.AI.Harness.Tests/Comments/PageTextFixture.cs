using GMForce.AI.Harness.Services.Notices;
using GMForce.AI.Harness.Tests.Comments.Sources;
using GMForce.AI.Harness.Tests.Host;

namespace GMForce.AI.Harness.Tests.Comments;

internal sealed class PageTextFixture
{
    [TestCaseSource(typeof(PageTextSource), nameof(PageTextSource.Cases))]
    public void MakeSafeForPeople(PageTextData data)
    {
        var text = PageText.Of(data.Text, 10);

        text.ShouldEqual(data.Expected);
    }
}
