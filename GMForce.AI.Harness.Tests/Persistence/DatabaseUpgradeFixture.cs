using GMForce.AI.Harness.Domain.Enumerations;
using GMForce.AI.Harness.Infrastructure.Persistence;
using GMForce.AI.Harness.Infrastructure.Persistence.TicketRuns;
using GMForce.AI.Harness.Tests.Host;
using GMForce.Bricks.Persistence.Dispatchers;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Time.Testing;

namespace GMForce.AI.Harness.Tests.Persistence;

internal sealed class DatabaseUpgradeFixture
{
    private const string CopyName = "harness.before-upgrade-20300101-120000.db";

    private static CancellationToken Cancellation => TestContext.CurrentContext.CancellationToken;

    [Test]
    public async Task CopyRunsBeforeMigrating()
    {
        using var folder = new DatabaseFolder();
        await using var context = ContextIn(folder);
        await StoreOldRun(context, folder);

        Upgrade(context);

        var outcome = new UpgradeOutcome(folder.Files(), await StoredReferences(context), await CopiedRuns(folder));
        outcome.ShouldEqual(new UpgradeOutcome([CopyName, DatabaseFolder.Database], ["AB#7"], 1));
    }

    [Test]
    public void LeaveCurrentDatabaseUncopied()
    {
        using var folder = new DatabaseFolder();
        using var context = ContextIn(folder);
        Upgrade(context);

        Upgrade(context);

        folder.Files().ShouldEqual([DatabaseFolder.Database]);
    }

    [Test]
    public async Task SkipMigrationWhenCopyFails()
    {
        using var folder = new DatabaseFolder();
        await using var context = ContextIn(folder);
        await StoreOldRun(context, folder);
        await File.WriteAllTextAsync(folder.PathOf(CopyName), "taken", Cancellation);

        var isRefused = IsRefused(context);

        var pending = await context.Database.GetPendingMigrationsAsync(Cancellation);
        (isRefused, pending.Count()).ShouldEqual((true, 1));
    }

    private static bool IsRefused(HarnessContext context)
    {
        try
        {
            Upgrade(context);
            return false;
        }
        catch (IOException)
        {
            return true;
        }
    }

    private static async Task StoreOldRun(HarnessContext context, DatabaseFolder folder)
    {
        await context.GetService<IMigrator>().MigrateAsync(StoredRuns.BeforeTrackers, Cancellation);
        await using var connection = new SqliteConnection(folder.ConnectionTo(DatabaseFolder.Database));
        await connection.OpenAsync(Cancellation);
        await StoredRuns.Insert(connection, Cancellation);
    }

    private static void Upgrade(HarnessContext context) =>
        new DatabaseUpgrade(context, new FakeTimeProvider(new DateTimeOffset(2030, 1, 1, 12, 0, 0, TimeSpan.Zero)),
            NullLogger<DatabaseUpgrade>.Instance).Run();

    private static async Task<string[]> StoredReferences(HarnessContext context) =>
        [.. (await new TicketRunRetrievalRepository(context, Tracker.AzureBoards).Unfinished(Cancellation)).Select(run => run.State.Ticket.Reference)];

    private static async Task<long> CopiedRuns(DatabaseFolder folder)
    {
        await using var connection = new SqliteConnection(folder.ConnectionTo(CopyName));
        await connection.OpenAsync(Cancellation);
        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(*) FROM TicketRuns";
        return (long)(await command.ExecuteScalarAsync(Cancellation) ?? 0L);
    }

    private static HarnessContext ContextIn(DatabaseFolder folder)
    {
        var dispatcher = new NoEventsDispatcher();
        return new HarnessContext(dispatcher, new EventsStore(dispatcher),
            new DbContextOptionsBuilder<HarnessContext>().UseSqlite(folder.ConnectionTo(DatabaseFolder.Database)).Options);
    }
}
