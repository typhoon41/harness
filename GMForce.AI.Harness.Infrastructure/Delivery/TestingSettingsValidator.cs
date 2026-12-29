using FluentValidation;
using GMForce.AI.Harness.Infrastructure.Configuration;
using GMForce.AI.Harness.Services.Settings;

namespace GMForce.AI.Harness.Infrastructure.Delivery;

public class TestingSettingsValidator : AbstractValidator<TestingSettings>
{
    public TestingSettingsValidator() => _ = RuleFor(settings => settings.Url).PlainAddress();
}
