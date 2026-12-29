using FluentValidation;
using GMForce.AI.Harness.Infrastructure.Configuration;

namespace GMForce.AI.Harness.Infrastructure.Processes;

public class WorkplaceSettingsValidator : AbstractValidator<WorkplaceSettings>
{
    public WorkplaceSettingsValidator()
    {
        _ = RuleFor(settings => settings.PrivateFolder).Required();
        _ = RuleFor(settings => settings.SharedFolder).Required();
        _ = RuleFor(settings => settings.AgentFolder).Required();
        _ = RuleFor(settings => settings.AgentHome).Required();
        _ = RuleFor(settings => settings.ReaderHome).Required();
        _ = RuleFor(settings => settings.AgentVariables).Required();
        _ = RuleFor(settings => settings.Shell).Required();
        _ = RuleFor(settings => settings.CommandTimeout).Positive();
    }
}
