using WeatherDashboard.Domain;

namespace WeatherDashboard.Presentation;

public sealed record RecordMeasurementRequest(
    Guid SensorId,
    MeasurementType Type,
    double Value,
    DateTime Timestamp);

public sealed record MeasurementResponse(
    Guid Id,
    Guid SensorId,
    string Type,
    double Value,
    DateTime Timestamp)
{
    public static MeasurementResponse From(Measurement m) =>
        new(m.Id, m.SensorId, m.Type.ToString(), m.Value, m.Timestamp);
}