using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Tests.Host;

namespace GMForce.AI.Harness.Tests.Humans.Sources;

internal static class AnswerSource
{
    /// <summary>The question and the end of the work are each told on both pages.</summary>
    public static HandledTicket Approved => HandledTicket.Published with { Comments = 2, PullRequestComments = 2 };

    public static HandledTicket Reworked => Approved with { Implementations = 2, Pushes = 2, Reviews = 2 };

    public static IEnumerable<TestCaseData> Cases
    {
        get
        {
            yield return Row("approval", new AnswerData(Approved, ByOwner("/approve")));
            yield return Row("approval with a reason", new AnswerData(Approved, ByOwner("  /Approve: blue is right")));
            yield return Row("account in other case", new AnswerData(Approved, new Remark("The-Owner", "/approve")));
            yield return Row("wanted changes", new AnswerData(Reworked, ByOwner("/request-changes\nUse red.")));
            yield return Row("changed mind", new AnswerData(Reworked, ByOwner("/approve"), ByOwner("/request-changes Use red.")));
            yield return Row("no answer", new AnswerData(HandledTicket.Asked));
            yield return Row("missing prefix", new AnswerData(HandledTicket.Asked, ByOwner("Looks good, /approve")));
            yield return Row("longer word", new AnswerData(HandledTicket.Asked, ByOwner("/approved")));
            yield return Row("stranger", new AnswerData(HandledTicket.Asked, new Remark("somebody", "/approve")));
        }
    }

    private static Remark ByOwner(string text) => new(SettingsValues.Owner, text);

    private static TestCaseData Row(string name, AnswerData data) => new TestCaseData(data).SetArgDisplayNames(name);
}
