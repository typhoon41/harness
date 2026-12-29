using Autofac;
using GMForce.AI.Harness.Services.Pickup;
using GMForce.AI.Harness.Services.Pickup.Gates;
using GMForce.Bricks.Initialization.Injection;

namespace GMForce.AI.Harness.Infrastructure.Configuration;

/// <summary>Registers when another ticket is taken, and which one.</summary>
public class PickupModule : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        // A gate can remember whether it was closed, so it has to outlive a single look at the tickets.
        _ = builder.RegisterAssemblyTypes(typeof(IPickupGate).Assembly).AssignableTo<IPickupGate>().As<IPickupGate>().SingleInstance();
        builder.SingleSelfRegistration<PickupMemory>();
        builder.RegisterSelfLifetimeScope<PickupGates>();
        builder.RegisterSelfLifetimeScope<TicketCandidates>();
        builder.RegisterSelfLifetimeScope<ConflictPrompt>();
        builder.RegisterSelfLifetimeScope<PickupAgent>();
        builder.RegisterSelfLifetimeScope<ComparisonHistory>();
        builder.RegisterSelfLifetimeScope<ConflictCheck>();
        builder.RegisterSelfLifetimeScope<TicketChooser>();
        builder.RegisterSelfLifetimeScope<TicketPickup>();
    }
}
