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
    private const string BeforeTrackers = "20261218133401_Initial";
    private const string StoredRun = """
        INSERT INTO TicketRuns (Id, TicketId, CreatedAt, IsFinished, OwesNotice, State)
        VALUES ('0193D5F0-0000-7000-8000-000000000001', '7', 1, 0, 0,
            '{"Ticket":{"Id":"7","Reference":"AB#7","Title":"Add a button","Url":"https://boards.example/7"},"Branch":"agent/7","Status":1,"CreatedAt":"2030-01-01T12:00:00+00:00"}')
        """;

    private static CancellationToken Cancellation => TestContext.CurrentContext.CancellationToken;

    [Test]
    public async Task KeepStoredRunsWithAzureBoards()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync(Cancellation);
        await using var context = ContextOn(connection);
        await context.GetService<IMigrator>().MigrateAsync(BeforeTrackers, Cancellation);
        await using var command = connection.CreateCommand();
        command.CommandText = StoredRun;
        _ = await command.ExecuteNonQueryAsync(Cancellation);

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
