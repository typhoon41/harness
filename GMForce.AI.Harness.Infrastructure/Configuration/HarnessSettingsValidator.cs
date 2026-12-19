using FluentValidation;
using GMForce.AI.Harness.Services.Settings;

namespace GMForce.AI.Harness.Infrastructure.Configuration;

public class HarnessSettingsValidator : AbstractValidator<HarnessSettings>
{
    public HarnessSettingsValidator()
    {
        _ = RuleFor(settings => settings.MaximumParallelRuns).InclusiveBetween(1, 20).WithMessage("must be between 1 and 20.");
        _ = RuleFor(settings => settings.PollInterval).Positive();
        _ = RuleFor(settings => settings.Models.Readiness.Model).Required();
        _ = RuleFor(settings => settings.Models.Readiness.Effort).Required();
        _ = RuleFor(settings => settings.Models.Implementation.Model).Required();
        _ = RuleFor(settings => settings.Models.Implementation.Effort).Required();
        _ = RuleFor(settings => settings.UsagePause.FirstRetry).Positive();
        _ = RuleFor(settings => settings.UsagePause.LongestRetry).GreaterThanOrEqualTo(settings => settings.UsagePause.FirstRetry)
            .WithMessage("must not be shorter than FirstRetry.");
        _ = RuleFor(settings => settings.Claude).SetValidator(new ClaudeSettingsValidator());
        _ = RuleFor(settings => settings.Repository).SetValidator(new RepositorySettingsValidator());
    }
}
