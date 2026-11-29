using WeatherDashboard.Application;
using WeatherDashboard.Domain;

namespace WeatherDashboard.Tests;

public sealed class FakeMeasurementRepository : IMeasurementRepository
{
    private readonly List<Measurement> _items = new();

    public Task SaveAsync(Measurement measurement)
    {
        _items.Add(measurement);
        return Task.CompletedTask;
    }

    public Task<Measurement?> FindByIdAsync(Guid id)
    {
        return Task.FromResult(_items.FirstOrDefault(m => m.Id == id));
    }

    public Task<IReadOnlyList<Measurement>> ListBySensorAsync(
        Guid sensorId,
        DateTime from,
        DateTime to)
    {
        IReadOnlyList<Measurement> result = _items
            .Where(m => m.SensorId == sensorId
                        && m.Timestamp >= from
                        && m.Timestamp <= to)
            .OrderBy(m => m.Timestamp)
            .ToList();

        return Task.FromResult(result);
    }
}