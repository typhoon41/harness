using System.Reflection;
using GMForce.Bricks.Persistence;
using GMForce.NDDD.Contracts;
using Microsoft.EntityFrameworkCore;

namespace GMForce.AI.Harness.Infrastructure.Persistence;

public class HarnessContext(IDispatchEvents eventsDispatcher, IStoreEvents eventsStore, DbContextOptions<HarnessContext> options)
    : BaseDbContext(eventsDispatcher, eventsStore, options)
{
    protected override Assembly CurrentAssembly => typeof(HarnessContext).Assembly;
}
