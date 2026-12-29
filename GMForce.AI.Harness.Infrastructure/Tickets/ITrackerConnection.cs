using Autofac.Core;
using GMForce.AI.Harness.Infrastructure.Configuration;

namespace GMForce.AI.Harness.Infrastructure.Tickets;

/// <summary>A system tickets can come from. Another one is a class like this, handed to the <see cref="TicketsModule"/>.</summary>
public interface ITrackerConnection
{
    /// <summary>What the settings and the stored runs call the tracker, so it never changes.</summary>
    string Name { get; }

    /// <summary>True for a character that ends a label in this tracker.</summary>
    bool SeparatesLabels(char character);

    /// <summary>Reads the tracker's own settings and returns what registers its ticket source.</summary>
    IModule Connect(SettingsReader settings);
}
