using System.Globalization;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace GMForce.AI.Harness.Infrastructure.Persistence;

/// <summary>Applies pending migrations, but never before a full copy of the stored runs exists beside the database.</summary>
public partial class DatabaseUpgrade(HarnessContext context, TimeProvider clock, ILogger<DatabaseUpgrade> logger)
{
    public void Run()
    {
        if (context.Database.GetAppliedMigrations().Any() && context.Database.GetPendingMigrations().Any())
        {
            Copy();
        }
        context.Database.Migrate();
    }

    private void Copy()
    {
        context.Database.OpenConnection();
        try
        {
            var source = (SqliteConnection)context.Database.GetDbConnection();
            var time = clock.GetUtcNow().ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture);
            var file = Path.ChangeExtension(source.DataSource, $"before-upgrade-{time}.db");
            var unfinished = $"{file}.unfinished";
            using (var destination = new SqliteConnection($"Data Source={unfinished};Pooling=False"))
            {
                source.BackupDatabase(destination);
            }
            File.Move(unfinished, file);
            LogCopy(file);
        }
        finally
        {
            context.Database.CloseConnection();
        }
    }

    [LoggerMessage(LogLevel.Information, "The database was copied to {File} before its upgrade")]
    private partial void LogCopy(string file);
}
