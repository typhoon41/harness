using System.ComponentModel;

namespace GMForce.AI.Harness.Domain.Models;

public record Finding(
    [property: Description("The file and line, as path:line. Empty when the finding is about the change as a whole.")] string Place,
    [property: Description("What is wrong, in one or two sentences.")] string What,
    [property: Description("What goes wrong because of it, or the name of the rule it breaks.")] string Why,
    [property: Description("How to solve it.")] string Suggestion,
    [property: Description("True when the change must not go on like this. False for an improvement it can go on without.")] bool Blocking)
{
    public string Weight() => Blocking ? "Must change" : "Could be better";
}
