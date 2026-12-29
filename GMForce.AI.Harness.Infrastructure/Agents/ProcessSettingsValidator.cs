using FluentValidation;
using GMForce.AI.Harness.Agents.Settings;

namespace GMForce.AI.Harness.Infrastructure.Agents;

public class ProcessSettingsValidator : AbstractValidator<ProcessSettings>
{
    public ProcessSettingsValidator(IReadOnlyList<string> providers, KnownStages stages)
    {
        _ = RuleFor(settings => settings.Agents)
            .Custom((agents, context) => CheckAll(new AgentSettingsValidator(providers), agents, "Agents", context));
        _ = RuleFor(settings => settings.Humans)
            .Custom((humans, context) => CheckAll(new HumanSettingsValidator(), humans, "Humans", context));
        _ = RuleFor(settings => settings.Stages).Custom((configured, context) =>
        {
            string[] agents = [.. context.InstanceToValidate.Agents.Keys];
            string[] unattended = [.. stages.Unattended, .. stages.Optional.Where(configured.ContainsKey)];
            CheckAll(new StageSettingsValidator(agents), Named(unattended, configured), "Stages", context);
            CheckAll(new JudgedStageValidator(agents, [.. context.InstanceToValidate.Humans.Keys]), Named(stages.Judged, configured), "Stages", context);
            foreach (var unknown in configured.Keys.Except(stages.All))
            {
                context.AddFailure($"Stages.{unknown}", $"is no stage. There are these: {string.Join(", ", stages.All)}.");
            }
        });
    }

    /// <summary>A stage that is missing from the settings is checked as an empty one, so every value it needs is named.</summary>
    private static IEnumerable<KeyValuePair<string, StageSettings>> Named(IReadOnlyList<string> names,
        IReadOnlyDictionary<string, StageSettings> configured) =>
        names.Select(name => KeyValuePair.Create(name, configured.GetValueOrDefault(name) ?? new StageSettings()));

    private static void CheckAll<TSettings>(IValidator<TSettings> validator, IEnumerable<KeyValuePair<string, TSettings>> entries, string group,
        ValidationContext<ProcessSettings> context)
    {
        foreach (var (name, settings) in entries)
        {
            foreach (var error in validator.Validate(settings).Errors)
            {
                context.AddFailure($"{group}.{name}.{error.PropertyName}", error.ErrorMessage);
            }
        }
    }
}
