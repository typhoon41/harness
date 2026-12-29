using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Services.Notices;

namespace GMForce.AI.Harness.Services.Runs.Reviews;

/// <summary>Writes down what was said about a change, for agents and for people.</summary>
public class ReviewText(ITemplateLibrary templates)
{
    private const int ShownRounds = 4;
    private const int LongestPart = PageText.Longest / (ShownRounds + 1);

    /// <summary>What every reviewer said in the round, each under its name.</summary>
    public string Findings(ReviewRound round) => string.Join("\n\n", round.Reviews.Select(Render));

    /// <summary>The whole round: the findings, what a person decided, and what became of them.</summary>
    public string Exchange(ReviewRound round) => Paragraphs(
        Findings(round),
        round.Answer is { } answer ? Render(answer) : "",
        round.Reply is { } reply ? templates.Render("Comments/reply", new Dictionary<string, string> { ["reply"] = reply }) : "");

    /// <summary>What the coding agent has to consider after a person has answered.</summary>
    public string Feedback(Question question, ReviewHistory reviews, PersonAnswer answer) =>
        Paragraphs(question.Reason, reviews.Latest() is { } latest ? Findings(latest) : "", Render(answer));

    /// <summary>The pull request's description, with the newest rounds below it.</summary>
    public string Description(TicketRunState state, PullRequestDraft draft)
    {
        var rounds = state.Reviews.Rounds.TakeLast(ShownRounds).Select(round => templates.Render("Comments/review-round", new Dictionary<string, string>
        {
            ["number"] = $"{round.Number}",
            ["verdict"] = round.Verdict(),
            ["exchange"] = PageText.Of(Exchange(round), LongestPart)
        }));
        return Paragraphs([PageText.Of(draft.Body(state.Ticket.Reference), LongestPart), .. rounds]);
    }

    private string Render(AgentReview review) => templates.Render("Comments/agent-review", new Dictionary<string, string>
    {
        ["agent"] = review.Agent,
        ["summary"] = review.Report.Summary,
        ["findings"] = string.Join("\n", review.Report.Findings.Select(Render))
    }).TrimEnd();

    private string Render(Finding finding) => templates.Render("Comments/finding", new Dictionary<string, string>
    {
        ["weight"] = finding.Weight(),
        ["place"] = finding.Place.Length > 0 ? $"`{finding.Place}`" : "the whole change",
        ["what"] = finding.What,
        ["why"] = finding.Why,
        ["suggestion"] = finding.Suggestion
    }).TrimEnd();

    private string Render(PersonAnswer answer) => templates.Render("Comments/answer", new Dictionary<string, string>
    {
        ["person"] = answer.Person,
        ["decision"] = answer.Decision,
        ["text"] = answer.Text
    }).TrimEnd();

    private static string Paragraphs(params IReadOnlyList<string> parts) =>
        string.Join("\n\n", parts.Select(part => part.Trim()).Where(part => part.Length > 0));
}
