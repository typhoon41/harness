using Autofac;
using GMForce.AI.Harness.Infrastructure.Templates;
using GMForce.AI.Harness.Services.Decisions;
using GMForce.AI.Harness.Services.Notices;
using GMForce.AI.Harness.Services.Runs;
using GMForce.AI.Harness.Services.Runs.Stages;
using GMForce.AI.Harness.Services.Scheduling;
using GMForce.AI.Harness.Services.Settings;
using GMForce.Bricks.Initialization.Injection;

namespace GMForce.AI.Harness.Infrastructure.Configuration;

public class ServicesModule(SettingsReader settings) : Module
{
    private static readonly StageChain Chain = new(
    [
        EstimationStage.StageName,
        CodingStage.StageName,
        PublishingStage.StageName,
        ReviewStage.StageName,
        HandoverStage.StageName
    ]);

    private readonly HarnessSettings _settings = settings.Read(HarnessSettings.Section, new HarnessSettingsValidator());
    private readonly TemplateSettings _templates = settings.Read(TemplateSettings.Section, new TemplateSettingsValidator());

    protected override void Load(ContainerBuilder builder)
    {
        _ = builder.RegisterInstance(_settings);
        _ = builder.RegisterInstance(_templates);
        _ = builder.RegisterInstance(TimeProvider.System);
        builder.SingleInterfaceRegistration<TemplateLibrary>();
        builder.SingleSelfRegistration<DecisionLog>();
        RegisterRuns(builder);
        RegisterScheduling(builder);
    }

    private static void RegisterRuns(ContainerBuilder builder)
    {
        _ = builder.RegisterInstance(Chain);
        builder.RegisterSelfLifetimeScope<RunJournal>();
        builder.RegisterSelfLifetimeScope<AgentSelection>();
        builder.RegisterSelfLifetimeScope<RunPipeline>();
        builder.RegisterSelfLifetimeScope<ChangeInspection>();
        builder.RegisterSelfLifetimeScope<CodingPrompt>();
        builder.RegisterSelfLifetimeScope<CodingSession>();
        builder.RegisterAllImplementationsIn(typeof(IStage).Assembly, typeof(IStage));
    }

    private static void RegisterScheduling(ContainerBuilder builder)
    {
        builder.RegisterSelfLifetimeScope<RunNotices>();
        builder.RegisterSelfLifetimeScope<NoticeDelivery>();
        builder.RegisterAllImplementationsIn(typeof(INoticeChannel).Assembly, typeof(INoticeChannel));
        builder.RegisterSelfLifetimeScope<TicketIntake>();
        builder.DefaultInterfaceRegistration<RunControl>();
        builder.SingleSelfRegistration<OrchestratorCondition>();
        builder.SingleSelfRegistration<RunScheduler>();
    }
}
