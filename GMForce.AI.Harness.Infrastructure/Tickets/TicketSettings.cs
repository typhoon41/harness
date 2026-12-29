using GMForce.AI.Harness.Services.Settings;

namespace GMForce.AI.Harness.Infrastructure.Tickets;

/// <summary>What is the same for every tracker. Changing the tracker means changing these values and nothing in the code.</summary>
public class TicketSettings
{
    public const string Section = $"{HarnessSettings.Section}:Tickets";

    /// <summary>The name of an <see cref="ITrackerConnection"/>.</summary>
    public string Source { get; init; } = "";

    /// <summary>Only tickets with this label, or tag in Azure Boards, are ever touched.</summary>
    public string ReadyLabel { get; init; } = "";

    /// <summary>The token for the tracker in <see cref="Source"/>.</summary>
    public string Token { get; init; } = "";

    public bool IsReadyLabel(string label) => string.Equals(label, ReadyLabel, StringComparison.OrdinalIgnoreCase);

    public bool Selects(ITrackerConnection tracker) => string.Equals(tracker.Name, Source, StringComparison.OrdinalIgnoreCase);
}
