using GMForce.AI.Harness.Services.Settings;

namespace GMForce.AI.Harness.Services.Pickup.Gates;

/// <summary>
/// Closes when more tickets wait for a person than the harness may work on, and opens again only below that number. Otherwise
/// every single answer would bring a new ticket, and with it perhaps the next question.
/// </summary>
public class WaitingGate(HarnessSettings settings) : IPickupGate
{
    // Nobody knows after a restart whether it was closed before, and closed is the safe guess.
    private bool _isClosed = true;

    public string? WhyClosed(Workload load)
    {
        var limit = settings.MaximumParallelRuns;
        _isClosed = _isClosed ? load.WaitingForPerson >= limit : load.WaitingForPerson > limit;
        return _isClosed ? $"{load.WaitingForPerson} tickets wait for a person. New ones follow when fewer than {limit} do." : null;
    }
}
