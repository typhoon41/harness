using Autofac;
using GMForce.AI.Harness.Services.Humans;
using GMForce.AI.Harness.Services.Runs.Reviews;
using GMForce.Bricks.Initialization.Injection;

namespace GMForce.AI.Harness.Infrastructure.Configuration;

/// <summary>Registers how agents judge a change and how people are asked about it.</summary>
public class ReviewModule : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        builder.RegisterSelfLifetimeScope<ReviewPanel>();
        builder.RegisterSelfLifetimeScope<ReviewPrompt>();
        builder.RegisterSelfLifetimeScope<ReviewText>();
        builder.RegisterSelfLifetimeScope<Escalation>();
        builder.RegisterAllImplementationsIn(typeof(IEscalationRule).Assembly, typeof(IEscalationRule));
        builder.RegisterSelfLifetimeScope<HumanGate>();
        builder.RegisterSelfLifetimeScope<PointlessQuestion>();
        builder.RegisterSelfLifetimeScope<AnswerIntake>();
        builder.RegisterSelfLifetimeScope<AnswerReminder>();
        builder.RegisterAllImplementationsIn(typeof(IAnswerPlace).Assembly, typeof(IAnswerPlace));
        builder.RegisterAllImplementationsIn(typeof(IAnswerKind).Assembly, typeof(IAnswerKind));
    }
}
