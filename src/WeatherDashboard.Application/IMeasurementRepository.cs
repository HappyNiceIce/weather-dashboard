using WeatherDashboard.Domain;

namespace WeatherDashboard.Application;

public interface IMeasurementRepository
{
    Task SaveAsync(Measurement measurement);

    Task<Measurement?> FindByIdAsync(Guid id);

    Task<IReadOnlyList<Measurement>> ListBySensorAsync(
        Guid sensorId,
        DateTime from,
        DateTime to);
}