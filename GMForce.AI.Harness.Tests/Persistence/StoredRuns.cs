using Microsoft.Data.Sqlite;

namespace GMForce.AI.Harness.Tests.Persistence;

/// <summary>Runs as earlier versions stored them.</summary>
internal static class StoredRuns
{
    public const string BeforeTrackers = "20261218133401_Initial";
    public const string BeforeNotices = "20261224231956_AddTracker";

    private const string OfAzureBoards = """
        INSERT INTO TicketRuns (Id, TicketId, CreatedAt, IsFinished, OwesNotice, State)
        VALUES ('0193D5F0-0000-7000-8000-000000000001', '7', 1, 0, 0,
            '{"Ticket":{"Id":"7","Reference":"AB#7","Title":"Add a button","Url":"https://boards.example/7"},"Branch":"agent/7","Status":1,"CreatedAt":"2030-01-01T12:00:00+00:00"}')
        """;

    private const string OfJira = """
        INSERT INTO TicketRuns (Id, Tracker, TicketId, CreatedAt, IsFinished, OwesNotice, State)
        VALUES ('0193D5F0-0000-7000-8000-000000000001', 2, 'PROJ-7', 1, 1, 1, json_set(
            '{"Ticket":{"Id":"PROJ-7","Reference":"PROJ-7","Title":"Add a button","Url":"https://jira.example/browse/PROJ-7","Tracker":2},"Branch":"agent/PROJ-7","CreatedAt":"2030-01-01T12:00:00+00:00","FinishedAt":"2030-01-01T13:00:00.9999999+00:00","Notice":{"Text":"It is unclear.","RemovesFlag":true,"IsDelivered":false}}',
            '$.Status', $status))
        """;

    public static Guid Id { get; } = Guid.Parse("0193D5F0-0000-7000-8000-000000000001");

    /// <summary>A run from the time when Azure Boards was the only tracker.</summary>
    public static async Task Insert(SqliteConnection connection, CancellationToken cancellationToken)
    {
        await using var command = connection.CreateCommand();
        command.CommandText = OfAzureBoards;
        _ = await command.ExecuteNonQueryAsync(cancellationToken);
    }

    /// <summary>A run with a numbered status and tracker that still owes its ticket a comment.</summary>
    public static async Task InsertNumbered(SqliteConnection connection, int status, CancellationToken cancellationToken)
    {
        await using var command = connection.CreateCommand();
        command.CommandText = OfJira;
        _ = command.Parameters.AddWithValue("$status", status);
        _ = await command.ExecuteNonQueryAsync(cancellationToken);
    }
}
