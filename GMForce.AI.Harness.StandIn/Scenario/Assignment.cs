using System.Text.Json.Nodes;

namespace GMForce.AI.Harness.StandIn.Scenario;

/// <summary>A kind of work the harness hands out.</summary>
/// <param name="Marker">Words that only the prompt for this kind has.</param>
/// <param name="AgentFor">Who has to do it for a ticket.</param>
/// <param name="Steps">What the played agent answers for a ticket, one per request.</param>
internal sealed record Assignment(string Marker, bool IsCoding, Func<Rehearsal, PlayedAgent> AgentFor, Func<Rehearsal, IReadOnlyList<JsonObject>> Steps)
{
    // A repair or rework repeats the first prompt, and a second review or test most of the first one, so those come before them.
    private static readonly Assignment[] All =
    [
        new("You decide whether a ticket", false, _ => PlayedAgent.Estimator, rehearsal => rehearsal.Estimation),
        Review("An earlier version was already reviewed", rehearsal => rehearsal.SecondReview),
        Review("You review a change", rehearsal => rehearsal.Review),
        Test(Rehearsal.MendedChange, rehearsal => rehearsal.SecondTest),
        Test("You test a change that is merged", rehearsal => rehearsal.Test),
        Coding("cannot be published yet", rehearsal => rehearsal.Repair),
        Coding("Your earlier change is already in the base branch", rehearsal => rehearsal.FollowUp),
        Coding("has already been worked on", rehearsal => rehearsal.Rework),
        Coding("Implement the ticket below", rehearsal => rehearsal.Steps)
    ];

    public static Assignment? In(string prompt) => All.FirstOrDefault(assignment => prompt.Contains(assignment.Marker, StringComparison.Ordinal));

    private static Assignment Review(string marker, Func<Rehearsal, IReadOnlyList<JsonObject>> steps) =>
        new(marker, false, rehearsal => rehearsal.Reviewer, steps);

    private static Assignment Test(string marker, Func<Rehearsal, IReadOnlyList<JsonObject>> steps) =>
        new(marker, false, _ => PlayedAgent.Quick, steps);

    private static Assignment Coding(string marker, Func<Rehearsal, IReadOnlyList<JsonObject>> steps) =>
        new(marker, true, rehearsal => rehearsal.Coder, steps);
}
