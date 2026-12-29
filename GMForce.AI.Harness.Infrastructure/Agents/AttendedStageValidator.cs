using FluentValidation;
using GMForce.AI.Harness.Agents.Settings;
using GMForce.AI.Harness.Infrastructure.Configuration;

namespace GMForce.AI.Harness.Infrastructure.Agents;

/// <summary>For a stage that asks or tells people something. Without anybody to ask, the run would wait forever.</summary>
public class AttendedStageValidator : AbstractValidator<StageSettings>
{
    /// <param name="humans">The names of every person in the settings.</param>
    public AttendedStageValidator(IReadOnlyCollection<string> humans)
    {
        _ = RuleFor(settings => settings.Humans).Filled();
        _ = RuleFor(settings => settings.Humans).Must(names => names.All(humans.Contains))
            .WithMessage("must name only people who are listed under Humans, spelled the same.");
    }
}
