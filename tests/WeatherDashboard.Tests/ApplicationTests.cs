using WeatherDashboard.Application;
using WeatherDashboard.Domain;
using Xunit;

namespace WeatherDashboard.Tests;

public sealed class ApplicationTests
{
    [Fact]
    public async Task Record_Saves_Measurement_In_Repository()
    {
        var repository = new FakeMeasurementRepository();
        var service = new RecordMeasurementService(repository);

        var result = await service.ExecuteAsync(
            new RecordMeasurementCommand(
                Guid.NewGuid(),
                MeasurementType.Humidity,
                55,
                DateTime.UtcNow.AddMinutes(-5)));

        var saved = await repository.FindByIdAsync(result.Id);

        Assert.NotNull(saved);
        Assert.Equal(55, saved!.Value);
    }

    [Fact]
    public async Task GetById_Throws_NotFound_When_Measurement_Is_Missing()
    {
        var service = new GetMeasurementByIdService(new FakeMeasurementRepository());

        await Assert.ThrowsAsync<NotFoundException>(() =>
            service.ExecuteAsync(Guid.NewGuid()));
    }

    [Fact]
    public async Task GetHistory_Throws_When_Period_Is_Invalid()
    {
        var service = new GetHistoryService(new FakeMeasurementRepository());

        await Assert.ThrowsAsync<DomainException>(() =>
            service.ExecuteAsync(
                Guid.NewGuid(),
                DateTime.UtcNow,
                DateTime.UtcNow.AddDays(-1)));
    }

    [Fact]
    public async Task GetHistory_Returns_Only_Measurements_In_Period()
    {
        var repository = new FakeMeasurementRepository();
        var sensorId = Guid.NewGuid();

        await repository.SaveAsync(new Measurement(
            Guid.NewGuid(), sensorId, MeasurementType.Humidity, 50,
            new DateTime(2026, 11, 10, 12, 0, 0, DateTimeKind.Utc)));

        await repository.SaveAsync(new Measurement(
            Guid.NewGuid(), sensorId, MeasurementType.Humidity, 60,
            new DateTime(2026, 10, 1, 12, 0, 0, DateTimeKind.Utc)));

        var service = new GetHistoryService(repository);

        var result = await service.ExecuteAsync(
            sensorId,
            new DateTime(2026, 11, 1, 0, 0, 0, DateTimeKind.Utc),
            new DateTime(2026, 11, 30, 0, 0, 0, DateTimeKind.Utc));

        Assert.Single(result);
        Assert.Equal(50, result[0].Value);
    }
}