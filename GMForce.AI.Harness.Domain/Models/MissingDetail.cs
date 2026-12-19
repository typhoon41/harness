using System.ComponentModel;

namespace GMForce.AI.Harness.Domain.Models;

public record MissingDetail(
    [property: Description("The missing or contradictory detail, as a question the ticket's author can answer.")] string What,
    [property: Description("What goes wrong if somebody guesses the answer.")] string Why,
    [property: Description("A concrete answer the author could accept as it is.")] string Suggestion);
