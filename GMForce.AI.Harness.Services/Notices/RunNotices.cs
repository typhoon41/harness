using GMForce.AI.Harness.Agents;
using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.Services.Notices;

public class RunNotices(ITemplateLibrary templates, TimeProvider clock)
{
    public Notice SentBack(TicketRun run, string summary, IReadOnlyList<MissingDetail> missing) =>
        OnTicket(run, "sent-back", new Dictionary<string, string> { ["summary"] = summary, ["missing"] = List(missing) }) with
        {
            RemovesFlag = true
        };

    public Notice Failed(TicketRun run, string reason) => OnTicket(run, "failed", new Dictionary<string, string> { ["reason"] = reason });

    public Notice Stopped(TicketRun run) => OnTicket(run, "stopped", new Dictionary<string, string>()) with { RemovesFlag = true };

    /// <summary>The agents are finished, and only a person can merge the pull request.</summary>
    public IReadOnlyList<Notice> ReadyToMerge(TicketRun run, Uri pullRequest) =>
    [
        On(PullRequestChannel.ChannelName, run, "ready-to-merge", new Dictionary<string, string>()),
        OnTicket(run, "completed", new Dictionary<string, string> { ["url"] = pullRequest.AbsoluteUri })
    ];

    /// <summary>Only on the ticket, because everybody who watches the pull request is told about the merge anyway.</summary>
    public Notice Merged(TicketRun run, Uri pullRequest, string commit) =>
        OnTicket(run, "merged", new Dictionary<string, string> { ["url"] = pullRequest.AbsoluteUri, ["commit"] = commit });

    public IReadOnlyList<Notice> ReadyForProduction(TicketRun run, IReadOnlyList<Person> people) =>
    [
        On(PullRequestChannel.ChannelName, run, "ready-for-production", new Dictionary<string, string>
        {
            ["people"] = string.Join(" ", people.Select(person => $"@{person.GitHub}"))
        }),
        OnTicket(run, "ready-for-production", new Dictionary<string, string>
        {
            ["people"] = string.Join(", ", people.Select(person => person.Name))
        })
    ];

    /// <summary>Brings the pull request's description up to date. It has no text, because the description is written at delivery.</summary>
    public Notice Described(TicketRun run) => Notice.For(run, DescriptionChannel.ChannelName, "", clock.GetUtcNow());

    /// <summary>Everything people write below it can be an answer.</summary>
    /// <param name="template">The name of a template for comments.</param>
    public Notice Question(string channel, TicketRun run, string template, IReadOnlyDictionary<string, string> values) =>
        On(channel, run, template, values).AsQuestion();

    public string List(IReadOnlyList<MissingDetail> missing) => string.Join("\n", missing.Select(detail =>
        templates.Render("Comments/missing-detail", new Dictionary<string, string>
        {
            ["what"] = detail.What,
            ["why"] = detail.Why,
            ["suggestion"] = detail.Suggestion
        })));

    private Notice OnTicket(TicketRun run, string template, IReadOnlyDictionary<string, string> values) =>
        On(TicketChannel.ChannelName, run, template, values);

    private Notice On(string channel, TicketRun run, string template, IReadOnlyDictionary<string, string> values) =>
        Notice.For(run, channel, templates.Render($"Comments/{template}", values), clock.GetUtcNow());
}
