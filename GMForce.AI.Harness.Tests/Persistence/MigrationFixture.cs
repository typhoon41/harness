using GMForce.AI.Harness.Domain.Enumerations;
using GMForce.AI.Harness.Infrastructure.Persistence;
using GMForce.AI.Harness.Infrastructure.Persistence.TicketRuns;
using GMForce.AI.Harness.Tests.Host;
using GMForce.Bricks.Persistence.Dispatchers;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GMForce.AI.Harness.Tests.Persistence;

internal sealed class MigrationFixture
{
    private static CancellationToken Cancellation => TestContext.CurrentContext.CancellationToken;

    [Test]
    public async Task KeepStoredRunsWithAzureBoards()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync(Cancellation);
        await using var context = ContextOn(connection);
        await context.GetService<IMigrator>().MigrateAsync(StoredRuns.BeforeTrackers, Cancellation);
        await StoredRuns.Insert(connection, Cancellation);

        await context.Database.MigrateAsync(Cancellation);

        var runs = await new TicketRunRetrievalRepository(context, Tracker.AzureBoards).Unfinished(Cancellation);
        runs.Select(run => $"{run.State.Ticket.Tracker.DisplayName} {run.State.Ticket.Reference}").ToArray().ShouldEqual(["AzureBoards AB#7"]);
    }

    private static HarnessContext ContextOn(SqliteConnection connection)
    {
        var dispatcher = new NoEventsDispatcher();
        return new HarnessContext(dispatcher, new EventsStore(dispatcher),
            new DbContextOptionsBuilder<HarnessContext>().UseSqlite(connection).Options);
    }
}
