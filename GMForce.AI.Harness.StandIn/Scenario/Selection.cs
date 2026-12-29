using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace GMForce.AI.Harness.StandIn.Scenario;

/// <summary>The question which ticket is next, and how the played Claude answers it.</summary>
internal static partial class Selection
{
    private const string Marker = "You choose the ticket that is worked on next";

    /// <summary>One ticket waits for as long as there is another one. Returns null when the prompt asks something else.</summary>
    public static JsonObject? AnswerTo(string prompt)
    {
        if (!prompt.Contains(Marker, StringComparison.Ordinal))
        {
            return null;
        }

        (string Reference, string Title)[] offered = [.. Offered.Matches(prompt).Select(ticket => (ticket.Groups[1].Value, ticket.Groups[2].Value))];
        var picked = offered.FirstOrDefault(ticket => ticket.Title != Rehearsal.Trespassing.Title, offered[0]);
        return Answers.Picked(picked.Reference, offered.TakeWhile(ticket => ticket != picked).Select(ticket => ticket.Reference));
    }

    [GeneratedRegex(@"^\[(.+)\], priority: .+\n# (.+)$", RegexOptions.Multiline)]
    private static partial Regex Offered { get; }
}
