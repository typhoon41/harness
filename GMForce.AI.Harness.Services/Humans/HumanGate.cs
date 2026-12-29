using GMForce.AI.Harness.Agents;
using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Services.Runs.Outcomes;

namespace GMForce.AI.Harness.Services.Humans;

/// <summary>Stops a run with a question and finds what the wanted people wrote about it. Everybody else's words are ignored.</summary>
public class HumanGate(IEnumerable<IAnswerPlace> places, HumanCatalogue humans)
{
    /// <param name="decider">Who wants a person: an agent, or the harness for a rule.</param>
    /// <param name="approvedStage">The stage that follows an approval.</param>
    public AskHuman Ask(TicketRun run, string decider, string reason, string approvedStage)
    {
        var notices = PlaceOf(run).Pose(run, reason, humans.WantedAt(run.State.Stage));
        return new AskHuman(decider, new Question(notices[0].Key, reason, approvedStage), notices);
    }

    /// <summary>Oldest first, with the people's names from the settings.</summary>
    public async Task<IReadOnlyList<PersonRemark>> RemarksOn(TicketRun run, Question question, CancellationToken cancellationToken)
    {
        var place = PlaceOf(run);
        var wanted = humans.WantedAt(run.State.Stage).ToLookup(place.AccountOf, person => person.Name, StringComparer.OrdinalIgnoreCase);
        var remarks = await place.RemarksAfter(run, question.Key, cancellationToken);
        return [.. remarks.SelectMany(remark => wanted[remark.Account].Take(1), (remark, name) => new PersonRemark(name, remark.Text))];
    }

    private IAnswerPlace PlaceOf(TicketRun run) => places.Single(place => place.Covers(run));
}
