using Microsoft.Data.Sqlite;

namespace WeatherDashboard.Infrastructure;

public sealed class SqliteDatabaseInitializer
{
    private readonly string _connectionString;

    public SqliteDatabaseInitializer(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task InitializeAsync()
    {
        EnsureDatabaseDirectoryExists();

        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        var command = connection.CreateCommand();
        command.CommandText = """
            CREATE TABLE IF NOT EXISTS measurements (
                id               TEXT PRIMARY KEY,
                sensor_id        TEXT NOT NULL,
                measurement_type TEXT NOT NULL,
                value            REAL NOT NULL,
                timestamp        TEXT NOT NULL
            );

            CREATE INDEX IF NOT EXISTS ix_measurements_sensor_timestamp
                ON measurements (sensor_id, timestamp);
            """;

        await command.ExecuteNonQueryAsync();
    }

    private void EnsureDatabaseDirectoryExists()
    {
        var builder = new SqliteConnectionStringBuilder(_connectionString);
        var directory = Path.GetDirectoryName(Path.GetFullPath(builder.DataSource));

        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }
    }
}