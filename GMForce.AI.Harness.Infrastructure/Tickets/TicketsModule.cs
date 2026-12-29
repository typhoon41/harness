using Autofac;
using Autofac.Core;
using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Infrastructure.AzureBoards;
using GMForce.AI.Harness.Infrastructure.Configuration;

namespace GMForce.AI.Harness.Infrastructure.Tickets;

/// <summary>Registers the tracker the settings name. The settings of the others are not even read, so they may stay incomplete.</summary>
public class TicketsModule : Module
{
    private readonly TicketSettings _settings;
    private readonly ITrackerConnection? _tracker;
    private readonly IModule? _source;

    public TicketsModule(SettingsReader settings, params IReadOnlyList<ITrackerConnection> trackers)
    {
        ArgumentNullException.ThrowIfNull(settings);
        settings.RefuseMoved($"{AzureBoardsSettings.Section}:ReadyTag", $"{TicketSettings.Section}:{nameof(TicketSettings.ReadyLabel)}");
        settings.RefuseMoved($"{AzureBoardsSettings.Section}:Token", $"{TicketSettings.Section}:{nameof(TicketSettings.Token)}");
        _settings = settings.Read(TicketSettings.Section, new TicketSettingsValidator(trackers));
        _tracker = trackers.FirstOrDefault(_settings.Selects);
        _source = _tracker?.Connect(settings);
    }

    protected override void Load(ContainerBuilder builder)
    {
        if (_tracker is null || _source is null)
        {
            throw new InvalidOperationException($"There is no ticket source '{_settings.Source}'.");
        }

        _ = builder.RegisterInstance(_settings);
        _ = builder.RegisterInstance(new ActiveTracker(_tracker.Name));
        _ = builder.RegisterModule(_source);
    }
}
