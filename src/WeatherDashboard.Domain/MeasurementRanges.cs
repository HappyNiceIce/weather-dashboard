namespace WeatherDashboard.Domain;

public static class MeasurementRanges
{
    public static (double Min, double Max) For(MeasurementType type) => type switch
    {
        MeasurementType.Temperature => (-90.0, 60.0),
        MeasurementType.Humidity => (0.0, 100.0),
        MeasurementType.Pressure => (800.0, 1100.0),
        MeasurementType.WindSpeed => (0.0, 120.0),
        _ => throw new DomainException($"Unknown measurement type: {type}.")
    };
}