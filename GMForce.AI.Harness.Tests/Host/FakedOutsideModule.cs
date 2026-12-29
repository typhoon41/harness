using Autofac;
using GMForce.AI.Harness.Agents;
using GMForce.AI.Harness.Domain.Contracts;

namespace GMForce.AI.Harness.Tests.Host;

/// <summary>Registers the fakes of everything outside the harness, in place of the real modules.</summary>
internal sealed class FakedOutsideModule(RehearsedHarness harness) : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        _ = builder.RegisterInstance(harness.Clock).As<TimeProvider>();
        _ = builder.RegisterInstance(harness.Tracker);
        _ = builder.RegisterInstance(harness.Tickets).As<ITicketSource>();
        _ = builder.RegisterInstance(harness.Agent).As<IAgentClient>();
        _ = builder.RegisterInstance(harness.Workspace).As<IWorkspace>();
        _ = builder.RegisterInstance(harness.PullRequests).As<IPullRequests>();
        _ = builder.RegisterInstance(harness.Checks).As<ICommitChecks>();
    }
}
