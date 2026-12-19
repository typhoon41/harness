using FluentValidation;

namespace GMForce.AI.Harness.Infrastructure.Templates;

public class TemplateSettingsValidator : AbstractValidator<TemplateSettings>
{
    public TemplateSettingsValidator() =>
        _ = RuleFor(settings => settings.ReplacementFolder).Must(folder => folder.Length == 0 || Directory.Exists(folder))
            .WithMessage("must be an existing folder or empty.");
}
