using FluentValidation;
using GMForce.AI.Harness.Infrastructure.Configuration;

namespace GMForce.AI.Harness.Codex;

public class CodexSettingsValidator : AbstractValidator<CodexSettings>
{
    public CodexSettingsValidator()
    {
        _ = RuleFor(settings => settings.ApiKey).Required();
        _ = RuleFor(settings => settings.ExecutablePath).Required();
        _ = RuleFor(settings => settings.ApiUrl).PlainAddress();
        _ = RuleFor(settings => settings.HarnessUrl).PlainAddress();
        _ = RuleFor(settings => settings.RunTimeout).Positive();
    }
}
