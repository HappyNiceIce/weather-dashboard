namespace WeatherDashboard.Domain;

public sealed class Sensor
{
    public Guid Id { get; }
    public Guid StationId { get; }
    public string Name { get; }
    public MeasurementType Type { get; }
    public string Unit { get; }

    public Sensor(Guid id, Guid stationId, string name, MeasurementType type, string unit)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("Sensor name must not be empty.");
        }

        if (string.IsNullOrWhiteSpace(unit))
        {
            throw new DomainException("Sensor unit must not be empty.");
        }

        Id = id;
        StationId = stationId;
        Name = name.Trim();
        Type = type;
        Unit = unit.Trim();
    }
}