using GMForce.AI.Harness.Domain.Models;
using GMForce.AI.Harness.Infrastructure.Persistence;
using GMForce.AI.Harness.Infrastructure.Persistence.Notices;
using GMForce.AI.Harness.Infrastructure.Persistence.TicketRuns;
using GMForce.AI.Harness.Tests.Host;
using GMForce.AI.Harness.Tests.Persistence.Sources;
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
        await using var connection = await Open();
        await using var context = ContextOn(connection);
        await context.GetService<IMigrator>().MigrateAsync(StoredRuns.BeforeTrackers, Cancellation);
        await StoredRuns.Insert(connection, Cancellation);

        await context.Database.MigrateAsync(Cancellation);

        var runs = await new TicketRunRetrievalRepository(context, Trackers.AzureBoards).Unfinished(Cancellation);
        runs.Select(run => $"{run.State.Ticket.Tracker} {run.State.Ticket.Reference}").ToArray().ShouldEqual(["AzureBoards AB#7"]);
    }

    [TestCaseSource(typeof(NumberedStatusSource), nameof(NumberedStatusSource.Cases))]
    public async Task ReadNumberedStatus(NumberedStatusData data)
    {
        await using var connection = await Open();
        await using var context = ContextOn(connection);
        await UpgradeNumberedRun(context, connection, data.Status);

        var run = await new TicketRunRetrievalRepository(context, Trackers.Jira).Latest("PROJ-7", Cancellation);

        Describe(run).ShouldEqual(data.Expected);
    }

    [Test]
    public async Task KeepOwedNotice()
    {
        await using var connection = await Open();
        await using var context = ContextOn(connection);
        await UpgradeNumberedRun(context, connection, 5);

        var notices = await new NoticeRetrievalRepository(context, Trackers.Jira).Owed(Cancellation);

        notices.ShouldEqual([
            new Notice(StoredRuns.Id, $"{StoredRuns.Id:N}-1893502800", StoredRuns.Id, "Jira", "PROJ-7", "Ticket", "It is unclear.", true)
        ]);
    }

    private static string Describe(TicketRun? run) =>
        $"{run?.State.Ticket.Tracker} {run?.State.Stage} {run?.State.Condition.Describe(run.State.Stage)} {run?.State.Condition.CanRetry}";

    private static async Task UpgradeNumberedRun(HarnessContext context, SqliteConnection connection, int status)
    {
        await context.GetService<IMigrator>().MigrateAsync(StoredRuns.BeforeNotices, Cancellation);
        await StoredRuns.InsertNumbered(connection, status, Cancellation);
        await context.Database.MigrateAsync(Cancellation);
    }

    private static async Task<SqliteConnection> Open()
    {
        var result = new SqliteConnection("Data Source=:memory:");
        await result.OpenAsync(Cancellation);
        return result;
    }

    private static HarnessContext ContextOn(SqliteConnection connection)
    {
        var dispatcher = new NoEventsDispatcher();
        return new HarnessContext(dispatcher, new EventsStore(dispatcher),
            new DbContextOptionsBuilder<HarnessContext>().UseSqlite(connection).Options);
    }
}
