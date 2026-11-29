using WeatherDashboard.Domain;

namespace WeatherDashboard.Application;

public sealed record RecordMeasurementCommand(
    Guid SensorId,
    MeasurementType Type,
    double Value,
    DateTime Timestamp);