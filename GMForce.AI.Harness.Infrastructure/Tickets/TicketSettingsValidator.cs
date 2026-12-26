using FluentValidation;
using GMForce.AI.Harness.Domain.Enumerations;
using GMForce.AI.Harness.Infrastructure.Configuration;

namespace GMForce.AI.Harness.Infrastructure.Tickets;

public class TicketSettingsValidator : AbstractValidator<TicketSettings>
{
    public TicketSettingsValidator()
    {
        _ = RuleFor(settings => settings.Source).Must(source => Tracker.Named(source) is not null)
            .WithMessage($"must be one of: {string.Join(", ", Tracker.All.Select(tracker => tracker.DisplayName))}.");
        _ = RuleFor(settings => settings.ReadyLabel).Must((settings, label) => (Tracker.Named(settings.Source) ?? Tracker.AzureBoards).IsSingleLabel(label))
            .WithMessage("is required and must be a single label, so that it can never mean every ticket. A Jira label has no spaces.");
        _ = RuleFor(settings => settings.Token).Required();
    }
}
