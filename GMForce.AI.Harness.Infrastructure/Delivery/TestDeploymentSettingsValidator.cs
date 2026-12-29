using FluentValidation;
using GMForce.AI.Harness.Infrastructure.Configuration;
using GMForce.AI.Harness.Services.Runs.Delivery;
using GMForce.AI.Harness.Services.Settings;

namespace GMForce.AI.Harness.Infrastructure.Delivery;

public class TestDeploymentSettingsValidator : AbstractValidator<TestDeploymentSettings>
{
    // GitHub's names for the ways to merge.
    private static readonly string[] MergeMethods = ["squash", "merge", "rebase"];

    public TestDeploymentSettingsValidator(IReadOnlyList<IRouteToTest> routes)
    {
        _ = RuleFor(settings => settings.Route).Must(route => routes.Any(known => known.Name == route))
            .WithMessage($"must be one of these: {string.Join(", ", routes.Select(route => route.Name))}.");
        _ = RuleFor(settings => settings.RequiredChecks).Filled()
            .When(settings => routes.Any(route => route.MergesUnseen && route.Name == settings.Route));
        _ = RuleFor(settings => settings.DeployedCheck).Required();
        _ = RuleFor(settings => settings.MergeMethod).Must(method => MergeMethods.Contains(method))
            .WithMessage($"must be one of these: {string.Join(", ", MergeMethods)}.");
        _ = RuleFor(settings => settings.LongestWait).Positive();
    }
}
