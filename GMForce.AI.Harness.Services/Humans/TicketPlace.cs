using GMForce.AI.Harness.Agents;
using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Services.Notices;

namespace GMForce.AI.Harness.Services.Humans;

/// <summary>The only page people know before there is a pull request.</summary>
public class TicketPlace(ITicketSource tickets, RunNotices notices, AnswerReminder reminder) : IAnswerPlace
{
    public string Name => "ticket";

    public bool Covers(TicketRun run) => !run.IsPublished;

    public IReadOnlyList<Notice> Pose(TicketRun run, string reason, IReadOnlyList<Person> wanted) =>
    [
        notices.Question(TicketChannel.ChannelName, run, "question-on-ticket", new Dictionary<string, string>
        {
            ["people"] = string.Join(", ", wanted.Select(person => person.Name)),
            ["reason"] = PageText.Of(reason),
            ["reminder"] = reminder.Text()
        })
    ];

    public Task<IReadOnlyList<Remark>> RemarksAfter(TicketRun run, string question, CancellationToken cancellationToken) =>
        tickets.RemarksAfter(run.State.Ticket.Id, question, cancellationToken);

    public string AccountOf(Person person) => person.Tracker;
}
