using FluentValidation;
using GMForce.AI.Harness.Agents.Settings;

namespace GMForce.AI.Harness.Infrastructure.Agents;

public class ProcessSettingsValidator : AbstractValidator<ProcessSettings>
{
    public ProcessSettingsValidator(IReadOnlyList<string> providers, KnownStages stages)
    {
        ArgumentNullException.ThrowIfNull(stages);
        _ = RuleFor(settings => settings.Agents)
            .Custom((agents, context) => CheckAll(new AgentSettingsValidator(providers), agents, "Agents", context));
        _ = RuleFor(settings => settings.Humans)
            .Custom((humans, context) => CheckAll(new HumanSettingsValidator(), humans, "Humans", context));
        _ = RuleFor(settings => settings.Stages).Custom((configured, context) =>
        {
            var settings = context.InstanceToValidate;
            string[] agents = [.. settings.Agents.Keys];
            string[] humans = [.. settings.Humans.Keys];
            string[] used = [.. stages.Required, .. stages.Optional.Where(settings.Includes)];
            CheckAll(new StageSettingsValidator(agents), Named(stages.Unattended.Intersect(used), configured), "Stages", context);
            CheckAll(new JudgedStageValidator(agents, humans), Named(stages.Judged.Intersect(used), configured), "Stages", context);
            CheckAll(new AttendedStageValidator(humans), Named(stages.Attended.Intersect(used), configured), "Stages", context);
            CheckNames(stages, configured, context);
        });
    }

    private static void CheckNames(KnownStages stages, IReadOnlyDictionary<string, StageSettings> configured, ValidationContext<ProcessSettings> context)
    {
        foreach (var unknown in configured.Keys.Except(stages.All))
        {
            context.AddFailure($"Stages.{unknown}", $"is no stage. There are these: {string.Join(", ", stages.All)}.");
        }

        foreach (var (name, _) in configured.Where(stage => !stage.Value.Enabled && stages.Required.Contains(stage.Key)))
        {
            context.AddFailure($"Stages.{name}.{nameof(StageSettings.Enabled)}", "must not be false, because no ticket can do without this stage.");
        }
    }

    /// <summary>A stage that is missing from the settings is checked as an empty one, so every value it needs is named.</summary>
    private static IEnumerable<KeyValuePair<string, StageSettings>> Named(IEnumerable<string> names,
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
