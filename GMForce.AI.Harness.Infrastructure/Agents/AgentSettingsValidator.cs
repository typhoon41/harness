using FluentValidation;
using GMForce.AI.Harness.Agents.Settings;
using GMForce.AI.Harness.Infrastructure.Configuration;

namespace GMForce.AI.Harness.Infrastructure.Agents;

public class AgentSettingsValidator : AbstractValidator<AgentSettings>
{
    public AgentSettingsValidator(IReadOnlyList<string> providers)
    {
        _ = RuleFor(settings => settings.Provider).Must(providers.Contains).WithMessage($"must be one of these: {string.Join(", ", providers)}.");
        _ = RuleFor(settings => settings.Model).Required();
        _ = RuleFor(settings => settings.Effort).Required();
        _ = RuleFor(settings => settings.GoodFor).Required();
    }
}
