using Autofac;
using Autofac.Extensions.DependencyInjection;
using GMForce.AI.Harness.Infrastructure.Agents;
using GMForce.AI.Harness.Infrastructure.Configuration;
using GMForce.AI.Harness.Infrastructure.Delivery;
using GMForce.AI.Harness.Infrastructure.Persistence;
using GMForce.AI.Harness.Services.Runs.Delivery;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Serilog;

namespace GMForce.AI.Harness.Tests.Host;

/// <summary>Puts the real modules and the fakes of a <see cref="RehearsedHarness"/> into one container.</summary>
internal static class RehearsedServices
{
    public static AutofacServiceProvider For(RehearsedHarness harness, string database, IEnumerable<KeyValuePair<string, string?>> settings)
    {
        var reader = new SettingsReader(SettingsValues.Example(settings));
        var builder = new ContainerBuilder();
        builder.Populate(Framework(database, harness.LogFolder));
        _ = builder.RegisterModule(new ServicesModule(reader));
        _ = builder.RegisterModule<PickupModule>();
        _ = builder.RegisterModule<ReviewModule>();
        var agents = new AgentsModule(reader, FakedAgent.Providers);
        _ = builder.RegisterModule(agents);
        _ = builder.RegisterModule(new DeliveryModule(reader, agents.Process, new MergeAfterReview(), new AwaitHumanMerge()));
        _ = builder.RegisterModule<PersistenceModule>();
        _ = builder.RegisterModule(new FakedOutsideModule(harness));
        reader.Complete();
        return new AutofacServiceProvider(builder.Build());
    }

    private static IServiceCollection Framework(string database, string logFolder)
    {
        var logger = new LoggerConfiguration().ReadFrom.Configuration(SettingsValues.LogFiles(logFolder)).CreateLogger();
        return new ServiceCollection()
            .AddLogging(logging => logging.AddSerilog(logger, dispose: true))
            .AddDbContext<HarnessContext>(options => options.UseSqlite($"Data Source={database};Pooling=False"));
    }
}
