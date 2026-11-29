using WeatherDashboard.Domain;
using Xunit;

namespace WeatherDashboard.Tests;

public sealed class DomainRulesTests
{
    [Fact]
    public void Measurement_Throws_When_Value_Is_Out_Of_Range()
    {
        Assert.Throws<DomainException>(() =>
            new Measurement(
                Guid.NewGuid(),
                Guid.NewGuid(),
                MeasurementType.Humidity,
                150,
                DateTime.UtcNow));
    }

    [Fact]
    public void Measurement_Throws_When_Timestamp_Is_In_The_Future()
    {
        Assert.Throws<DomainException>(() =>
            new Measurement(
                Guid.NewGuid(),
                Guid.NewGuid(),
                MeasurementType.Temperature,
                20,
                DateTime.UtcNow.AddHours(1)));
    }

    [Fact]
    public void Measurement_Is_Created_For_Valid_Data()
    {
        var measurement = new Measurement(
            Guid.NewGuid(),
            Guid.NewGuid(),
            MeasurementType.Pressure,
            1013,
            DateTime.UtcNow.AddMinutes(-5));

        Assert.Equal(1013, measurement.Value);
    }

    [Fact]
    public void Sensor_Throws_When_Name_Is_Empty()
    {
        Assert.Throws<DomainException>(() =>
            new Sensor(
                Guid.NewGuid(),
                Guid.NewGuid(),
                " ",
                MeasurementType.Humidity,
                "%"));
    }
}