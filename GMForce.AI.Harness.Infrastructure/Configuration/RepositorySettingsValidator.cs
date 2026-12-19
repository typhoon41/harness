using FluentValidation;
using GMForce.AI.Harness.Services.Settings;

namespace GMForce.AI.Harness.Infrastructure.Configuration;

public class RepositorySettingsValidator : AbstractValidator<RepositorySettings>
{
    public RepositorySettingsValidator()
    {
        _ = RuleFor(settings => settings.Url).PlainAddress();
        _ = RuleFor(settings => settings.BaseBranch).Required();
        _ = RuleFor(settings => settings.BranchPattern).Must(pattern => pattern.Contains("{id}", StringComparison.Ordinal))
            .WithMessage("must contain {id}, so that every ticket gets its own branch.");
        _ = RuleFor(settings => settings.AuthorName).Required();
        _ = RuleFor(settings => settings.AuthorEmail).Required();
        _ = RuleFor(settings => settings.CommitPattern).Pattern();
    }
}
