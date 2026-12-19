using GMForce.AI.Harness.Domain.Enumerations;
using GMForce.AI.Harness.Domain.Models;

namespace GMForce.AI.Harness.Services.Runs;

/// <summary>Moves a run on from the statuses it accepts. The pipeline saves the run after each step.</summary>
public interface IRunStep
{
    bool Accepts(RunStatus status);

    Task Execute(TicketRun run, CancellationToken cancellationToken);
}
