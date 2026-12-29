using FluentValidation;
using GMForce.AI.Harness.Agents.Settings;
using GMForce.AI.Harness.Infrastructure.Configuration;

namespace GMForce.AI.Harness.Infrastructure.Agents;

public class HumanSettingsValidator : AbstractValidator<HumanSettings>
{
    public HumanSettingsValidator()
    {
        _ = RuleFor(settings => settings.GitHub).Required();
        _ = RuleFor(settings => settings.Tracker).Required();
    }
}
