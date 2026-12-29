using GMForce.AI.Harness.Agents;
using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Services.Decisions;
using GMForce.AI.Harness.Services.Notices;
using GMForce.AI.Harness.Services.Runs;
using GMForce.AI.Harness.Services.Runs.Reviews;

namespace GMForce.AI.Harness.Services.Humans;

/// <summary>Lets the runs go on whose question a person has answered.</summary>
public class AnswerIntake(
    ITicketSource tickets,
    ITicketRunRetrievalRepository runs,
    HumanGate gate,
    IEnumerable<IAnswerKind> kinds,
    ReviewText texts,
    RunNotices notices,
    RunJournal journal,
    DecisionLog decisions,
    IAgentActivity activity)
{
    private const string NotUnderstood =
        $"Your answer was not understood. It has to start with {AnswerPrefix.Approve} or {AnswerPrefix.RequestChanges}.";

    public async Task TakeAnswers(CancellationToken cancellationToken)
    {
        foreach (var run in await runs.Unfinished(cancellationToken))
        {
            if (run.State.Question is { } question && await IsSettled(run, question, cancellationToken))
            {
                activity.Forget(run.Id);
                await journal.Save(run, cancellationToken);
            }
        }
    }

    private async Task<bool> IsSettled(TicketRun run, Question question, CancellationToken cancellationToken)
    {
        if (await tickets.Find(run.State.Ticket.Id, cancellationToken) is not { IsFlagged: true })
        {
            run.StopWaiting();
            return true;
        }

        var remarks = await gate.RemarksOn(run, question, cancellationToken);
        if (remarks.LastOrDefault(remark => AnswerPrefix.IsIn(remark.Text)) is { } answer)
        {
            Settle(run, question, answer, remarks);
            return true;
        }

        if (remarks.Count > 0)
        {
            activity.Report(run.Id, NotUnderstood);
        }

        return false;
    }

    /// <summary>The last answer decides, but the agent gets everything the wanted people wrote.</summary>
    private void Settle(TicketRun run, Question question, PersonRemark answer, IReadOnlyList<PersonRemark> remarks)
    {
        var kind = kinds.Single(candidate => AnswerPrefix.IsIn(answer.Text, candidate.Prefix));
        var text = string.Join("\n\n", remarks.Select(remark => AnswerPrefix.Remove(remark.Text)).Where(remark => remark.Length > 0));
        var decision = new PersonAnswer(answer.Person, kind.Meaning, text);
        decisions.Add(run, new Decision(answer.Person, kind.Meaning, text.Length > 0 ? text : "No reason was given."));
        run.Settle(decision, kind.StageAfter(question), texts.Feedback(run.State.Reviews, decision));
        if (run.IsPublished)
        {
            run.Owe(notices.Described(run));
        }
    }
}
