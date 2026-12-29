using FluentValidation;
using GMForce.AI.Harness.Infrastructure.Configuration;

namespace GMForce.AI.Harness.Infrastructure.Tickets;

public class TicketSettingsValidator : AbstractValidator<TicketSettings>
{
    public TicketSettingsValidator(IReadOnlyList<ITrackerConnection> trackers)
    {
        _ = RuleFor(settings => settings.Source).Must((settings, _) => trackers.Any(settings.Selects))
            .WithMessage($"must be one of: {string.Join(", ", trackers.Select(tracker => tracker.Name))}.");
        _ = RuleFor(settings => settings.ReadyLabel).Must((settings, label) => IsSingleLabel(label, trackers.FirstOrDefault(settings.Selects)))
            .WithMessage("is required and must be a single label, so that it can never mean every ticket. A Jira label has no spaces.");
        _ = RuleFor(settings => settings.Token).Required();
    }

    private static bool IsSingleLabel(string label, ITrackerConnection? tracker) =>
        !string.IsNullOrWhiteSpace(label) && (tracker is null || !label.Any(tracker.SeparatesLabels));
}
