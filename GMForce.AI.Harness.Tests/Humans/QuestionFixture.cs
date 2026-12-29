using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Tests.Host;
using GMForce.AI.Harness.Tests.Humans.Sources;

namespace GMForce.AI.Harness.Tests.Humans;

internal sealed class QuestionFixture
{
    private const string Reminder =
        "**Start your answer with one of these, or it is ignored:** `/approve` to continue, `/request-changes` followed by what must change.";

    [TestCaseSource(typeof(QuestionSource), nameof(QuestionSource.Cases))]
    public async Task EndWithReminder(QuestionData data)
    {
        await using var harness = new RehearsedHarness();
        data.Arrange(harness);

        await harness.Handle(Tickets.Flagged);

        harness.Tickets.Comments().Concat(harness.PullRequests.Comments()).Select(message => message.TrimEnd()[^Reminder.Length..]).ToArray()
            .ShouldEqual([.. Enumerable.Repeat(Reminder, data.ExpectedMessages)]);
    }

    /// <remarks>The mark tells from where on a comment on the ticket can be an answer.</remarks>
    [TestCaseSource(typeof(QuestionSource), nameof(QuestionSource.Cases))]
    public async Task CarryMarkOfQuestion(QuestionData data)
    {
        await using var harness = new RehearsedHarness();
        data.Arrange(harness);

        await harness.Handle(Tickets.Flagged);

        Assert.That(harness.Tickets.CommentKeys().Concat(harness.PullRequests.CommentKeys()), Has.All.StartWith(Notice.QuestionMark));
    }
}
