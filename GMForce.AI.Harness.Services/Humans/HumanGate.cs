using GMForce.AI.Harness.Agents;
using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Services.Runs;
using GMForce.AI.Harness.Services.Runs.Outcomes;

namespace GMForce.AI.Harness.Services.Humans;

/// <summary>Stops a run with a question and finds what the wanted people wrote about it. Everybody else's words are ignored.</summary>
public class HumanGate(IEnumerable<IAnswerPlace> places, HumanCatalogue humans, StageChain chain)
{
    /// <param name="decider">Who wants a person: an agent, or the harness for a rule.</param>
    /// <param name="approvedStage">The stage that follows an approval.</param>
    public AskHuman Ask(TicketRun run, string decider, string reason, string approvedStage)
    {
        ArgumentNullException.ThrowIfNull(run);
        var notices = PlaceOf(run).Pose(run, reason, WantedAt(run.State.Stage));
        return new AskHuman(decider, new Question(notices[0].Key, reason, approvedStage), notices);
    }

    /// <summary>Reminds people who read about the question somewhere else.</summary>
    public string HowToAnswer(TicketRun run) =>
        $"Answer on the {PlaceOf(run).Name}, and start with {AnswerPrefix.Approve} or {AnswerPrefix.RequestChanges}.";

    /// <summary>Oldest first, with the people's names from the settings.</summary>
    public async Task<IReadOnlyList<PersonRemark>> RemarksOn(TicketRun run, Question question, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(run);
        ArgumentNullException.ThrowIfNull(question);
        var place = PlaceOf(run);
        var wanted = WantedAt(run.State.Stage).ToLookup(place.AccountOf, person => person.Name, StringComparer.OrdinalIgnoreCase);
        var remarks = await place.RemarksAfter(run, question.Key, cancellationToken);
        return [.. remarks.SelectMany(remark => wanted[remark.Account].Take(1), (remark, name) => new PersonRemark(name, remark.Text))];
    }

    /// <summary>The settings do not list a stage such as merging. It belongs to the people of the next one they do list.</summary>
    private IReadOnlyList<Person> WantedAt(string stage) =>
        chain.After(stage).Prepend(stage).Select(humans.WantedAt).FirstOrDefault(people => people.Count > 0) ?? [];

    private IAnswerPlace PlaceOf(TicketRun run) => places.Single(place => place.Covers(run));
}
