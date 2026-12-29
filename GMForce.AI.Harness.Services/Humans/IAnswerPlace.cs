using GMForce.AI.Harness.Agents;
using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.Services.Humans;

/// <summary>A page where people are asked and where they answer.</summary>
public interface IAnswerPlace
{
    /// <summary>What people call the page.</summary>
    string Name { get; }

    /// <summary>True for exactly one place per run.</summary>
    bool Covers(TicketRun run);

    /// <summary>Everything to be written about the question. The first notice is the question itself.</summary>
    IReadOnlyList<Notice> Pose(TicketRun run, string reason, IReadOnlyList<Person> wanted);

    /// <summary>What anybody wrote after the question, oldest first.</summary>
    Task<IReadOnlyList<Remark>> RemarksAfter(TicketRun run, string question, CancellationToken cancellationToken);

    string AccountOf(Person person);
}
