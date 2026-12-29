using GMForce.AI.Harness.Infrastructure.Logging;
using GMForce.AI.Harness.Tests.Host;

namespace GMForce.AI.Harness.Tests.Logging;

internal sealed class LogContentFixture
{
    private const string Emoji = "\U0001F600";

    [Test]
    public void SplitLongContentWithoutLoss()
    {
        var start = new string('a', LogContent.LongestPart);
        var middle = new string('b', LogContent.LongestPart);

        var parts = new LogContent("").Parts($"{start}{middle}end");

        parts.ToArray().ShouldEqual([new LogPart(1, 3, start), new LogPart(2, 3, middle), new LogPart(3, 3, "end")]);
    }

    [Test]
    public void KeepCharactersWhole()
    {
        var start = new string('a', LogContent.LongestPart - 1);

        var parts = new LogContent("").Parts($"{start}{Emoji}");

        parts.ToArray().ShouldEqual([new LogPart(1, 2, start), new LogPart(2, 2, Emoji)]);
    }

    [Test]
    public void HideSecretBetweenParts()
    {
        var start = new string('a', LogContent.LongestPart - 2);

        var parts = new LogContent(SettingsValues.Secret).Parts($"{start}{SettingsValues.Secret}");

        string.Concat(parts.Select(part => part.Text)).ShouldEqual($"{start}{LogContent.Mask}");
    }

    [Test]
    public void HideSecretsOfAllProviders()
    {
        var content = new LogContent("", "first-secret", "second-secret");

        var hidden = content.Hide("first-secret and second-secret");

        hidden.ShouldEqual($"{LogContent.Mask} and {LogContent.Mask}");
    }
}
