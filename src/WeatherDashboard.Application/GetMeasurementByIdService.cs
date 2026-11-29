using WeatherDashboard.Domain;

namespace WeatherDashboard.Application;

public sealed class GetMeasurementByIdService
{
    private readonly IMeasurementRepository _repository;

    public GetMeasurementByIdService(IMeasurementRepository repository)
    {
        _repository = repository;
    }

    public async Task<Measurement> ExecuteAsync(Guid id)
    {
        var measurement = await _repository.FindByIdAsync(id);

        if (measurement is null)
        {
            throw new NotFoundException($"Measurement with id '{id}' was not found.");
        }

        return measurement;
    }
}