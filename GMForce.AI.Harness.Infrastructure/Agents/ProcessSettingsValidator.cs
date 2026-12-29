using FluentValidation;
using GMForce.AI.Harness.Agents.Settings;

namespace GMForce.AI.Harness.Infrastructure.Agents;

public class ProcessSettingsValidator : AbstractValidator<ProcessSettings>
{
    /// <param name="stages">The stages that need an agent.</param>
    public ProcessSettingsValidator(IReadOnlyList<string> providers, IReadOnlyList<string> stages)
    {
        _ = RuleFor(settings => settings.Agents).Custom((agents, context) =>
        {
            foreach (var (name, agent) in agents)
            {
                Check(new AgentSettingsValidator(providers), agent, $"Agents.{name}", context);
            }
        });
        _ = RuleFor(settings => settings.Stages).Custom((configured, context) =>
        {
            var validator = new StageSettingsValidator([.. context.InstanceToValidate.Agents.Keys]);
            foreach (var stage in stages)
            {
                Check(validator, configured.GetValueOrDefault(stage) ?? new StageSettings(), $"Stages.{stage}", context);
            }

            foreach (var unknown in configured.Keys.Except(stages))
            {
                context.AddFailure($"Stages.{unknown}", $"is no stage. There are these: {string.Join(", ", stages)}.");
            }
        });
    }

    private static void Check<TSettings>(IValidator<TSettings> validator, TSettings settings, string name, ValidationContext<ProcessSettings> context)
    {
        foreach (var error in validator.Validate(settings).Errors)
        {
            context.AddFailure($"{name}.{error.PropertyName}", error.ErrorMessage);
        }
    }
}
