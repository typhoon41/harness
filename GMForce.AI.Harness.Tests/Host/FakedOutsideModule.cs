using Autofac;
using GMForce.AI.Harness.Domain.Contracts;
using GMForce.AI.Harness.Infrastructure.Claude;

namespace GMForce.AI.Harness.Tests.Host;

/// <summary>Registers the played versions of everything outside the harness, in place of the real modules.</summary>
public class PlayedOutsideModule(RehearsedHarness harness) : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        _ = builder.RegisterInstance(harness.Clock).As<TimeProvider>();
        _ = builder.RegisterInstance(harness.Tickets).As<ITicketSource>();
        _ = builder.RegisterInstance(harness.Claude).As<IClaudeClient>();
        _ = builder.RegisterInstance(harness.Workspace).As<IWorkspace>();
        _ = builder.RegisterInstance(harness.PullRequests).As<IPullRequestPublisher>();
        _ = builder.RegisterType<RunActivity>().As<IRunActivity>().SingleInstance();
    }
}
