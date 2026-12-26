namespace GMForce.AI.Harness.Tests.Persistence;

/// <summary>A folder of its own for one database file and its copies.</summary>
internal sealed class DatabaseFolder : IDisposable
{
    public const string Database = "harness.db";
    private readonly DirectoryInfo _folder = Directory.CreateTempSubdirectory("harness-database-");

    public string PathOf(string file) => Path.Combine(_folder.FullName, file);

    public string ConnectionTo(string file) => $"Data Source={PathOf(file)};Pooling=False";

    /// <summary>The databases, without the files SQLite keeps beside an open one.</summary>
    public string[] Files() => [.. _folder.GetFiles("*.db").Select(file => file.Name).Order(StringComparer.Ordinal)];

    public void Dispose() => _folder.Delete(true);
}
