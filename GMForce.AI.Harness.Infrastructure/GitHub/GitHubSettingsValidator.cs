using FluentValidation;
using GMForce.AI.Harness.Infrastructure.Configuration;

namespace GMForce.AI.Harness.Infrastructure.GitHub;

public class GitHubSettingsValidator : AbstractValidator<GitHubSettings>
{
    public GitHubSettingsValidator()
    {
        _ = RuleFor(settings => settings.ApiUrl).PlainAddress();
        _ = RuleFor(settings => settings.Token).Required();
    }
}
