using FluentValidation;
using GMForce.AI.Harness.Infrastructure.Configuration;

namespace GMForce.AI.Harness.Infrastructure.Jira;

public class JiraSettingsValidator : AbstractValidator<JiraSettings>
{
    public JiraSettingsValidator()
    {
        _ = RuleFor(settings => settings.Url).PlainAddress();
        _ = RuleFor(settings => settings.ApiUrl).PlainAddress().When(settings => settings.ApiUrl is not null);
        _ = RuleFor(settings => settings.Project).Required();
        _ = RuleFor(settings => settings.Email).Required();
        _ = RuleFor(settings => settings.ReferencePattern).NamesTicket();
        _ = RuleFor(settings => settings.TextFields).Filled();
    }
}
