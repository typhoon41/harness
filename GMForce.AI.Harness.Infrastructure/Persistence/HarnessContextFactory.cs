using GMForce.Bricks.Persistence.Dispatchers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace GMForce.AI.Harness.Infrastructure.Persistence;

/// <summary>Lets <c>dotnet ef</c> create migrations without the settings and secrets of a running harness.</summary>
public class HarnessContextFactory : IDesignTimeDbContextFactory<HarnessContext>
{
    public HarnessContext CreateDbContext(string[] args)
    {
        var dispatcher = new NoEventsDispatcher();
        var options = new DbContextOptionsBuilder<HarnessContext>().UseSqlite("Data Source=design.db").Options;
        return new HarnessContext(dispatcher, new EventsStore(dispatcher), options);
    }
}
