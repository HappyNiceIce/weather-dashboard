using System.Globalization;
using Microsoft.Data.Sqlite;
using WeatherDashboard.Application;
using WeatherDashboard.Domain;

namespace WeatherDashboard.Infrastructure;

public sealed class SqliteMeasurementRepository : IMeasurementRepository
{
    private const string DateFormat = "O";

    private readonly string _connectionString;

    public SqliteMeasurementRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task SaveAsync(Measurement measurement)
    {
        try
        {
            await using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();

            var command = connection.CreateCommand();
            command.CommandText = """
                INSERT INTO measurements (id, sensor_id, measurement_type, value, timestamp)
                VALUES ($id, $sensorId, $type, $value, $timestamp);
                """;

            command.Parameters.AddWithValue("$id", measurement.Id.ToString());
            command.Parameters.AddWithValue("$sensorId", measurement.SensorId.ToString());
            command.Parameters.AddWithValue("$type", measurement.Type.ToString());
            command.Parameters.AddWithValue("$value", measurement.Value);
            command.Parameters.AddWithValue(
                "$timestamp",
                measurement.Timestamp.ToString(DateFormat, CultureInfo.InvariantCulture));

            await command.ExecuteNonQueryAsync();
        }
        catch (SqliteException ex)
        {
            throw new DataAccessException("Unable to save measurement.", ex);
        }
    }

    public async Task<Measurement?> FindByIdAsync(Guid id)
    {
        try
        {
            await using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();

            var command = connection.CreateCommand();
            command.CommandText = """
                SELECT id, sensor_id, measurement_type, value, timestamp
                FROM measurements
                WHERE id = $id;
                """;

            command.Parameters.AddWithValue("$id", id.ToString());

            await using var reader = await command.ExecuteReaderAsync();
            if (!await reader.ReadAsync())
            {
                return null;
            }

            return MapMeasurement(reader);
        }
        catch (SqliteException ex)
        {
            throw new DataAccessException("Unable to read measurement.", ex);
        }
    }

    public async Task<IReadOnlyList<Measurement>> ListBySensorAsync(
        Guid sensorId,
        DateTime from,
        DateTime to)
    {
        try
        {
            var result = new List<Measurement>();

            await using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();

            var command = connection.CreateCommand();
            command.CommandText = """
                SELECT id, sensor_id, measurement_type, value, timestamp
                FROM measurements
                WHERE sensor_id = $sensorId
                  AND timestamp >= $from
                  AND timestamp <= $to
                ORDER BY timestamp;
                """;

            command.Parameters.AddWithValue("$sensorId", sensorId.ToString());
            command.Parameters.AddWithValue(
                "$from",
                from.ToUniversalTime().ToString(DateFormat, CultureInfo.InvariantCulture));
            command.Parameters.AddWithValue(
                "$to",
                to.ToUniversalTime().ToString(DateFormat, CultureInfo.InvariantCulture));

            await using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                result.Add(MapMeasurement(reader));
            }

            return result;
        }
        catch (SqliteException ex)
        {
            throw new DataAccessException("Unable to read measurements.", ex);
        }
    }

    private static Measurement MapMeasurement(SqliteDataReader reader)
    {
        return new Measurement(
            Guid.Parse(reader.GetString(0)),
            Guid.Parse(reader.GetString(1)),
            Enum.Parse<MeasurementType>(reader.GetString(2)),
            reader.GetDouble(3),
            DateTime.Parse(
                reader.GetString(4),
                CultureInfo.InvariantCulture,
                DateTimeStyles.RoundtripKind));
    }
}