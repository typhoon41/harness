namespace GMForce.AI.Harness.Domain.Models;

/// <content>What the agents find out about the ticket and do for it.</content>
public partial class TicketRun
{
    /// <summary>The stage and the agents that were chosen for it, for people to read.</summary>
    public string CurrentWork => State.ChoicesFor(State.Stage) is { Count: > 0 } choices
        ? $"{State.Stage} by {string.Join(" and ", choices.Select(choice => choice.Agent))}"
        : State.Stage;

    /// <param name="choices">Who really does the later stages, which can differ from what the estimate proposed.</param>
    public void Accept(string fingerprint, Estimate estimate, IReadOnlyList<AgentChoice> choices) => Change(State with
    {
        Fingerprint = fingerprint,
        Complexity = estimate.Complexity,
        LikelyPaths = estimate.LikelyPaths,
        Choices = choices
    });

    /// <summary>
    /// Forgets what was found out about an earlier text of the ticket. What is published stays, and so does what people have said
    /// about it, because they would not say it again.
    /// </summary>
    public void StartOver() => Change(State with
    {
        Fingerprint = null,
        Complexity = null,
        LikelyPaths = [],
        Choices = [],
        SessionId = null,
        SessionAgent = null,
        RepairRounds = 0,
        Problems = null,
        Concern = null,
        ReviewedCommit = null,
        EarlierCost = Cost,
        SessionCost = 0
    });

    /// <summary>Replaces the choices of the stages that are named. The others keep theirs.</summary>
    public void Choose(IReadOnlyList<AgentChoice> choices) => Change(State with
    {
        Choices = [.. State.Choices.Where(kept => !choices.Any(choice => choice.IsFor(kept.Stage))), .. choices]
    });

    public void Work(Guid sessionId, string agent) => Change(State with
    {
        SessionId = sessionId,
        SessionAgent = agent,
        EarlierCost = Cost,
        SessionCost = 0
    });

    /// <param name="sessionCost">The whole cost of the coding session so far.</param>
    public void Spend(decimal sessionCost) => Change(State with { SessionCost = sessionCost });

    /// <summary>Adds the cost of a session that nobody continues.</summary>
    public void Pay(decimal cost) => Change(State with { EarlierCost = State.EarlierCost + cost });

    public bool CanRepair(int maximumRounds) => State.RepairRounds < maximumRounds;

    public void Repair(string problems) =>
        Change(State with { Round = State.Round + 1, RepairRounds = State.RepairRounds + 1, Problems = problems });

    /// <param name="summary">What the agent says about its work. After a review it is the reply to the findings.</param>
    /// <param name="concern">Why a person has to decide about the change, or null.</param>
    public void Propose(PullRequestDraft pullRequest, string checkedCommit, string summary, string? concern) => Change(State with
    {
        PullRequest = pullRequest,
        CheckedCommit = checkedCommit,
        Feedback = null,
        Concern = concern,
        Reviews = State.Reviews.WithReply(summary)
    });

    public void Publish(Uri pullRequestUrl, string commit) =>
        Change(State with { PullRequestUrl = pullRequestUrl, PublishedCommit = commit });

    public void Review(ReviewRound round) => Change(State with { Reviews = State.Reviews.Add(round), ReviewedCommit = round.Commit });

    /// <param name="feedback">Everything that has to change.</param>
    public void Rework(string stage, string feedback) => Change(State with
    {
        Stage = stage,
        Round = State.Round + 1,
        RepairRounds = 0,
        Problems = null,
        Feedback = feedback,
        Concern = null,
        Wait = null
    });
}
