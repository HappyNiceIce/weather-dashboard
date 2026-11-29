namespace WeatherDashboard.Domain;

public sealed class Measurement
{
    public Guid Id { get; }
    public Guid SensorId { get; }
    public MeasurementType Type { get; }
    public double Value { get; }
    public DateTime Timestamp { get; }

    public Measurement(
        Guid id,
        Guid sensorId,
        MeasurementType type,
        double value,
        DateTime timestamp)
    {
        if (double.IsNaN(value) || double.IsInfinity(value))
        {
            throw new DomainException("Measurement value must be a finite number.");
        }

        var (min, max) = MeasurementRanges.For(type);
        if (value < min || value > max)
        {
            throw new DomainException(
                $"Value {value} is out of range [{min}; {max}] for {type}.");
        }

        var utc = timestamp.ToUniversalTime();
        if (utc > DateTime.UtcNow.AddMinutes(1))
        {
            throw new DomainException("Measurement timestamp must not be in the future.");
        }

        Id = id;
        SensorId = sensorId;
        Type = type;
        Value = value;
        Timestamp = utc;
    }
}