using Autofac;
using GMForce.AI.Harness.Agents;
using GMForce.AI.Harness.Infrastructure.Templates;
using GMForce.AI.Harness.Services.Runs;
using GMForce.AI.Harness.Services.Runs.Stages;
using GMForce.AI.Harness.Services.Scheduling;
using GMForce.AI.Harness.Services.Settings;
using GMForce.AI.Harness.Services.Usage;
using GMForce.Bricks.Initialization.Injection;

namespace GMForce.AI.Harness.Infrastructure.Configuration;

public class ServicesModule(SettingsReader settings) : Module
{
    private readonly HarnessSettings _settings = settings.Read(HarnessSettings.Section, new HarnessSettingsValidator());
    private readonly TemplateSettings _templates = settings.Read(TemplateSettings.Section, new TemplateSettingsValidator());

    protected override void Load(ContainerBuilder builder)
    {
        _ = builder.RegisterInstance(_settings);
        _ = builder.RegisterInstance(_templates);
        _ = builder.RegisterInstance(TimeProvider.System);
        builder.SingleInterfaceRegistration<TemplateLibrary>();
        RegisterAgents(builder);
        RegisterRuns(builder);
        RegisterScheduling(builder);
    }

    private static void RegisterAgents(ContainerBuilder builder)
    {
        builder.SingleInterfaceRegistration<AgentActivity>();
        builder.DefaultInterfaceRegistration<UsageGate>();
        builder.RegisterSelfLifetimeScope<PatientAgent>();
    }

    private static void RegisterRuns(ContainerBuilder builder)
    {
        _ = builder.RegisterInstance(new StageChain([EstimationStage.StageName, CodingStage.StageName, PublishingStage.StageName]));
        builder.RegisterSelfLifetimeScope<RunJournal>();
        builder.RegisterSelfLifetimeScope<RunNotices>();
        builder.RegisterSelfLifetimeScope<RunPipeline>();
        builder.RegisterSelfLifetimeScope<ChangeInspection>();
        builder.RegisterSelfLifetimeScope<CodingSession>();
        builder.RegisterAllImplementationsIn(typeof(IStage).Assembly, typeof(IStage));
    }

    private static void RegisterScheduling(ContainerBuilder builder)
    {
        builder.RegisterSelfLifetimeScope<TicketIntake>();
        builder.RegisterSelfLifetimeScope<NoticeDelivery>();
        builder.DefaultInterfaceRegistration<RunControl>();
        builder.SingleSelfRegistration<OrchestratorCondition>();
        builder.SingleSelfRegistration<RunScheduler>();
    }
}
