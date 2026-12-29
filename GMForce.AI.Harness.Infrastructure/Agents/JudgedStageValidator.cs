using FluentValidation;
using GMForce.AI.Harness.Agents.Settings;

namespace GMForce.AI.Harness.Infrastructure.Agents;

/// <summary>For a stage in which an agent can ask for a person.</summary>
public class JudgedStageValidator : AbstractValidator<StageSettings>
{
    /// <param name="agents">The names of every agent in the settings.</param>
    /// <param name="humans">The names of every person in the settings.</param>
    public JudgedStageValidator(IReadOnlyCollection<string> agents, IReadOnlyCollection<string> humans)
    {
        Include(new StageSettingsValidator(agents));
        Include(new AttendedStageValidator(humans));
        _ = RuleFor(settings => settings.Reviewers).GreaterThan(0).WithMessage("must be at least 1.");
        _ = RuleFor(settings => settings.MaximumRounds).GreaterThan(0).WithMessage("must be at least 1.");
    }
}
