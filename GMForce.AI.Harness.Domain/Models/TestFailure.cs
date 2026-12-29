using System.ComponentModel;

namespace GMForce.AI.Harness.Domain.Models;

public record TestFailure(
    [property: Description("What the ticket wants to happen.")] string Expected,
    [property: Description("What happened instead, with the status, text or value you got.")] string Actual,
    [property: Description("The exact steps, commands or requests that show it.")] string Steps);
