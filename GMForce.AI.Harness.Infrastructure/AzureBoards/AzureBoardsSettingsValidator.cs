using FluentValidation;
using GMForce.AI.Harness.Infrastructure.Configuration;

namespace GMForce.AI.Harness.Infrastructure.AzureBoards;

public class AzureBoardsSettingsValidator : AbstractValidator<AzureBoardsSettings>
{
    public AzureBoardsSettingsValidator()
    {
        _ = RuleFor(settings => settings.Url).PlainAddress();
        _ = RuleFor(settings => settings.Project).Required();
        _ = RuleFor(settings => settings.ReferencePattern).NamesTicket();
        _ = RuleFor(settings => settings.TextFields).Filled();
    }
}
