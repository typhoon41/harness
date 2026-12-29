using Autofac;
using GMForce.AI.Harness.Infrastructure.Persistence.DeclinedComparisons;
using GMForce.AI.Harness.Infrastructure.Persistence.Notices;
using GMForce.AI.Harness.Infrastructure.Persistence.TicketRuns;
using GMForce.AI.Harness.Infrastructure.Persistence.UsagePauses;
using GMForce.Bricks.Initialization.Injection;
using GMForce.Bricks.Initialization.Injection.Modules;
using GMForce.Bricks.Persistence.Dispatchers;

namespace GMForce.AI.Harness.Infrastructure.Persistence;

public class PersistenceModule : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        _ = builder.RegisterModule<OrmModule<HarnessContext>>();
        builder.DefaultInterfaceRegistration<NoEventsDispatcher>();
        builder.DefaultInterfaceRegistration<EventsStore>();
        builder.DefaultInterfaceRegistration<TicketRunRetrievalRepository>();
        builder.DefaultInterfaceRegistration<TicketRunModificationRepository>();
        builder.DefaultInterfaceRegistration<NoticeRetrievalRepository>();
        builder.DefaultInterfaceRegistration<NoticeModificationRepository>();
        builder.DefaultInterfaceRegistration<UsagePauseRetrievalRepository>();
        builder.DefaultInterfaceRegistration<UsagePauseModificationRepository>();
        builder.DefaultInterfaceRegistration<DeclinedComparisonRetrievalRepository>();
        builder.DefaultInterfaceRegistration<DeclinedComparisonModificationRepository>();
        builder.RegisterSelfLifetimeScope<DatabaseUpgrade>();
    }
}
