using System.Text.Json.Nodes;

namespace GMForce.AI.Harness.StandIn.Scenario;

/// <summary>A kind of work the harness hands out.</summary>
/// <param name="Marker">Words that only the prompt for this kind has.</param>
/// <param name="Steps">What the played Claude answers for a ticket, one per request.</param>
internal sealed record Assignment(string Marker, bool IsCoding, Func<Rehearsal, IReadOnlyList<JsonObject>> Steps)
{
    // A repair or rework repeats the first prompt, and a second review most of the first one, so those come before them.
    private static readonly Assignment[] All =
    [
        new("You decide whether a ticket", false, rehearsal => rehearsal.Estimation),
        new("An earlier version was already reviewed", false, rehearsal => rehearsal.SecondReview),
        new("You review a change", false, rehearsal => rehearsal.Review),
        new("cannot be published yet", true, rehearsal => rehearsal.Repair),
        new("has already been worked on", true, rehearsal => rehearsal.Rework),
        new("Implement the ticket below", true, rehearsal => rehearsal.Steps)
    ];

    public static Assignment? In(string prompt) => All.FirstOrDefault(assignment => prompt.Contains(assignment.Marker, StringComparison.Ordinal));
}
