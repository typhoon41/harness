using FluentValidation;
using GMForce.AI.Harness.Infrastructure.Configuration;

namespace GMForce.AI.Harness.Infrastructure.AzureBoards;

public class AzureBoardsSettingsValidator : AbstractValidator<AzureBoardsSettings>
{
    public AzureBoardsSettingsValidator()
    {
        _ = RuleFor(settings => settings.Url).PlainAddress();
        _ = RuleFor(settings => settings.Project).Required();
        _ = RuleFor(settings => settings.ReadyTag).Must(tag => !string.IsNullOrWhiteSpace(tag) && !tag.Contains(';', StringComparison.Ordinal))
            .WithMessage("is required and must be a single tag, so that it can never mean every ticket.");
        _ = RuleFor(settings => settings.ReferencePattern).Must(pattern => pattern.Contains("{id}", StringComparison.Ordinal))
            .WithMessage("must contain {id}.");
        _ = RuleFor(settings => settings.TextFields).Filled();
        _ = RuleFor(settings => settings.Token).Required();
    }
}
