using FluentValidation;
using GMForce.AI.Harness.Services.Settings;

namespace GMForce.AI.Harness.Infrastructure.Configuration;

public class ClaudeSettingsValidator : AbstractValidator<ClaudeSettings>
{
    public ClaudeSettingsValidator()
    {
        _ = RuleFor(settings => settings.ExecutablePath).Required();
        _ = RuleFor(settings => settings.ApiUrl).PlainAddress().When(settings => settings.ApiUrl is not null);
        _ = RuleFor(settings => settings.RunTimeout).Positive();
        _ = RuleFor(settings => settings.MaximumRepairRounds).GreaterThanOrEqualTo(0).WithMessage("must not be negative.");
        _ = RuleFor(settings => settings.ReadinessTools).Filled();
        _ = RuleFor(settings => settings.ImplementationTools).Filled();
    }
}
