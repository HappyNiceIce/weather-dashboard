using WeatherDashboard.Domain;

namespace WeatherDashboard.Application;

public sealed class GetHistoryService
{
    private readonly IMeasurementRepository _repository;

    public GetHistoryService(IMeasurementRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<Measurement>> ExecuteAsync(
        Guid sensorId,
        DateTime from,
        DateTime to)
    {
        if (from > to)
        {
            throw new DomainException("Start date must not be later than end date.");
        }

        return await _repository.ListBySensorAsync(sensorId, from, to);
    }
}