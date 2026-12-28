using Microsoft.Data.Sqlite;

namespace GMForce.AI.Harness.Tests.Persistence;

/// <summary>Runs as earlier versions stored them.</summary>
internal static class StoredRuns
{
    public const string BeforeTrackers = "20261218133401_Initial";

    private const string OfAzureBoards = """
        INSERT INTO TicketRuns (Id, TicketId, CreatedAt, IsFinished, OwesNotice, State)
        VALUES ('0193D5F0-0000-7000-8000-000000000001', '7', 1, 0, 0,
            '{"Ticket":{"Id":"7","Reference":"AB#7","Title":"Add a button","Url":"https://boards.example/7"},"Branch":"agent/7","Status":1,"CreatedAt":"2030-01-01T12:00:00+00:00"}')
        """;

    public static async Task Insert(SqliteConnection connection, CancellationToken cancellationToken)
    {
        await using var command = connection.CreateCommand();
        command.CommandText = OfAzureBoards;
        _ = await command.ExecuteNonQueryAsync(cancellationToken);
    }
}
