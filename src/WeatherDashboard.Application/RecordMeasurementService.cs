using WeatherDashboard.Domain;

namespace WeatherDashboard.Application;

public sealed class RecordMeasurementService
{
    private readonly IMeasurementRepository _repository;

    public RecordMeasurementService(IMeasurementRepository repository)
    {
        _repository = repository;
    }

    public async Task<Measurement> ExecuteAsync(RecordMeasurementCommand command)
    {
        var measurement = new Measurement(
            Guid.NewGuid(),
            command.SensorId,
            command.Type,
            command.Value,
            command.Timestamp);

        await _repository.SaveAsync(measurement);

        return measurement;
    }
}