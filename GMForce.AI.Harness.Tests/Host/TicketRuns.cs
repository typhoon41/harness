using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.Tests.Host;

/// <summary>Runs of <see cref="Tickets.Numbered"/> tickets, as far as a test needs them.</summary>
internal static class TicketRuns
{
    private static readonly DateTimeOffset Start = new(2030, 1, 1, 11, 0, 0, TimeSpan.Zero);

    /// <summary>Just taken, so nobody knows yet what it touches.</summary>
    public static TicketRun Taken(int id) =>
        TicketRun.For(Tickets.Numbered(id).Identity, $"agent/{id}", "Estimation", Start.AddSeconds(id));

    public static TicketRun Estimated(int id)
    {
        var result = Taken(id);
        result.Accept(Tickets.Numbered(id).Fingerprint(), new Estimate(true, "Clear.", [], 2, "One button.", ["src/button.ts"], []), []);
        result.Enter("Coding");
        return result;
    }

    public static TicketRun Waiting(int id)
    {
        var result = Estimated(id);
        result.Ask(new Question("question", "Two colours are possible.", "Handover"));
        return result;
    }
}
