using FluentValidation;
using GMForce.AI.Harness.Agents.Settings;
using GMForce.AI.Harness.Infrastructure.Configuration;

namespace GMForce.AI.Harness.Infrastructure.Agents;

public class StageSettingsValidator : AbstractValidator<StageSettings>
{
    /// <param name="agents">The names of every agent in the settings.</param>
    public StageSettingsValidator(IReadOnlyCollection<string> agents)
    {
        _ = RuleFor(settings => settings.Agents).Filled();
        _ = RuleFor(settings => settings.Agents).Must(names => names.All(agents.Contains))
            .WithMessage("must name only agents that are listed under Agents, spelled the same.");
        _ = RuleFor(settings => settings.Tools).Filled();
    }
}
