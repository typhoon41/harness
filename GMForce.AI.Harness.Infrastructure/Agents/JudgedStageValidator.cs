using FluentValidation;
using GMForce.AI.Harness.Agents.Settings;
using GMForce.AI.Harness.Infrastructure.Configuration;

namespace GMForce.AI.Harness.Infrastructure.Agents;

/// <summary>For a stage in which an agent can ask for a person. Without anybody to ask, the run would wait forever.</summary>
public class JudgedStageValidator : AbstractValidator<StageSettings>
{
    /// <param name="agents">The names of every agent in the settings.</param>
    /// <param name="humans">The names of every person in the settings.</param>
    public JudgedStageValidator(IReadOnlyCollection<string> agents, IReadOnlyCollection<string> humans)
    {
        Include(new StageSettingsValidator(agents));
        _ = RuleFor(settings => settings.Humans).Filled();
        _ = RuleFor(settings => settings.Humans).Must(names => names.All(humans.Contains))
            .WithMessage("must name only people who are listed under Humans, spelled the same.");
        _ = RuleFor(settings => settings.Reviewers).GreaterThan(0).WithMessage("must be at least 1.");
        _ = RuleFor(settings => settings.MaximumRounds).GreaterThan(0).WithMessage("must be at least 1.");
    }
}
