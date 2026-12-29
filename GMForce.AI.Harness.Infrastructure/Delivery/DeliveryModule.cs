using Autofac;
using FluentValidation;
using GMForce.AI.Harness.Agents.Settings;
using GMForce.AI.Harness.Infrastructure.Configuration;
using GMForce.AI.Harness.Services.Runs;
using GMForce.AI.Harness.Services.Runs.Delivery;
using GMForce.AI.Harness.Services.Runs.Delivery.Obstacles;
using GMForce.AI.Harness.Services.Settings;
using GMForce.Bricks.Initialization.Injection;

namespace GMForce.AI.Harness.Infrastructure.Delivery;

/// <summary>Registers what happens after the review. The settings of a stage that is switched off are not even read.</summary>
public class DeliveryModule : Module
{
    private static readonly string[] AfterDeployment = [TestingStage.StageName, ProductionNoticeStage.StageName];
    private readonly ProcessSettings _process;
    private readonly IReadOnlyList<IRouteToTest> _routes;
    private readonly TestDeploymentSettings _deployment;
    private readonly TestingSettings _testing;

    public DeliveryModule(SettingsReader settings, ProcessSettings process, params IReadOnlyList<IRouteToTest> routes)
    {
        ArgumentNullException.ThrowIfNull(settings);
        _process = process;
        _routes = routes;
        _deployment = Read(settings, TestDeploymentStage.StageName, new TestDeploymentSettingsValidator(routes));
        _testing = Read(settings, TestingStage.StageName, new TestingSettingsValidator());
        foreach (var stage in AfterDeployment.Where(stage => process.Includes(stage) && !process.Includes(TestDeploymentStage.StageName)))
        {
            settings.Refuse($"{SectionOf(stage)} needs {SectionOf(TestDeploymentStage.StageName)}, because without it nothing is merged.");
        }
    }

    protected override void Load(ContainerBuilder builder)
    {
        _ = builder.RegisterInstance(_deployment);
        _ = builder.RegisterInstance(_testing);
        _ = builder.RegisterInstance(new StageOrder(_process, _deployment, _routes).Chain());
        builder.RegisterSelfLifetimeScope<Patience>();
        builder.RegisterSelfLifetimeScope<TestText>();
        builder.RegisterSelfLifetimeScope<MergeRepair>();
        builder.RegisterSelfLifetimeScope<MergeObstacles>();
        builder.RegisterSelfLifetimeScope<UnwantedChange>();
        builder.RegisterSelfLifetimeScope<UnreviewedCommit>();
        builder.RegisterSelfLifetimeScope<OutdatedBranch>();
        builder.RegisterSelfLifetimeScope<OpenCheck>();
    }

    private TSettings Read<TSettings>(SettingsReader settings, string stage, IValidator<TSettings> validator) where TSettings : class, new() =>
        _process.Includes(stage) ? settings.Read(SectionOf(stage), validator) : new TSettings();

    private static string SectionOf(string stage) => $"{nameof(ProcessSettings.Stages)}:{stage}";
}
