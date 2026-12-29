using GMForce.AI.Harness.Agents;
using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Services.Notices;
using GMForce.AI.Harness.Services.Runs.Reviews;

namespace GMForce.AI.Harness.Services.Humans;

/// <summary>People see the change there, so it is the place as soon as there is a pull request.</summary>
public class PullRequestPlace(IPullRequests pullRequests, RunNotices notices, ReviewText texts, AnswerReminder reminder) : IAnswerPlace
{
    /// <summary>Leaves room for the findings in the same comment.</summary>
    private const int LongestReason = 10_000;

    public string Name => "pull request";

    public bool Covers(TicketRun run) => run.IsPublished;

    public IReadOnlyList<Notice> Pose(TicketRun run, string reason, IReadOnlyList<Person> wanted) =>
    [
        notices.Question(PullRequestChannel.ChannelName, run, "question-on-pull-request", new Dictionary<string, string>
        {
            ["people"] = string.Join(" ", wanted.Select(person => $"@{person.GitHub}")),
            ["reason"] = PageText.Of(reason, LongestReason),
            ["findings"] = run.State.Reviews.Latest() is { } latest ? PageText.Of(texts.Findings(latest)) : "",
            ["reminder"] = reminder.Text()
        }),
        notices.Question(TicketChannel.ChannelName, run, "question-elsewhere", new Dictionary<string, string>
        {
            ["url"] = AddressOf(run).AbsoluteUri,
            ["reminder"] = reminder.Text()
        })
    ];

    public Task<IReadOnlyList<Remark>> RemarksAfter(TicketRun run, string question, CancellationToken cancellationToken) =>
        pullRequests.RemarksAfter(AddressOf(run), question, cancellationToken);

    public string AccountOf(Person person) => person.GitHub;

    private static Uri AddressOf(TicketRun run) =>
        run.State.PullRequestUrl ?? throw new InvalidOperationException($"Run {run.Id} has no pull request.");
}
