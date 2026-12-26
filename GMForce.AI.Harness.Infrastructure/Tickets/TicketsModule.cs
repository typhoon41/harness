using Autofac;
using Autofac.Core;
using GMForce.AI.Harness.Domain.Enumerations;
using GMForce.AI.Harness.Infrastructure.AzureBoards;
using GMForce.AI.Harness.Infrastructure.Configuration;
using GMForce.AI.Harness.Infrastructure.Jira;

namespace GMForce.AI.Harness.Infrastructure.Tickets;

/// <summary>Registers the tracker the settings name. The settings of the others are not even read, so they may stay incomplete.</summary>
public class TicketsModule : Module
{
    private readonly TicketSettings _settings;
    private readonly Tracker? _tracker;
    private readonly IModule? _source;

    public TicketsModule(SettingsReader settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        settings.RefuseMoved($"{AzureBoardsSettings.Section}:ReadyTag", $"{TicketSettings.Section}:{nameof(TicketSettings.ReadyLabel)}");
        settings.RefuseMoved($"{AzureBoardsSettings.Section}:Token", $"{TicketSettings.Section}:{nameof(TicketSettings.Token)}");
        _settings = settings.Read(TicketSettings.Section, new TicketSettingsValidator());
        _tracker = Tracker.Named(_settings.Source);
        _source = _tracker is null ? null : SourceOf(_tracker, settings);
    }

    protected override void Load(ContainerBuilder builder)
    {
        if (_tracker is null || _source is null)
        {
            throw new InvalidOperationException($"There is no ticket source '{_settings.Source}'.");
        }
        _ = builder.RegisterInstance(_settings);
        _ = builder.RegisterInstance(_tracker);
        _ = builder.RegisterModule(_source);
    }

    private static IModule SourceOf(Tracker tracker, SettingsReader settings) =>
        tracker == Tracker.Jira ? new JiraModule(settings) : new AzureBoardsModule(settings);
}
