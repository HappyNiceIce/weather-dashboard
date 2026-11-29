namespace WeatherDashboard.Domain;

public sealed class Station
{
    public Guid Id { get; }
    public string Name { get; }
    public string Location { get; }

    public Station(Guid id, string name, string location)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("Station name must not be empty.");
        }

        Id = id;
        Name = name.Trim();
        Location = location?.Trim() ?? string.Empty;
    }
}