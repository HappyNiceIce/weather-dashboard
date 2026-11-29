using System.Text.Json.Serialization;
using WeatherDashboard.Application;
using WeatherDashboard.Infrastructure;
using WeatherDashboard.Presentation;

var builder = WebApplication.CreateBuilder(args);


Directory.SetCurrentDirectory(builder.Environment.ContentRootPath);


var connectionString =
    builder.Configuration.GetConnectionString("Default")
    ?? throw new InvalidOperationException("Connection string 'Default' is missing.");

builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton(new SqliteDatabaseInitializer(connectionString));
builder.Services.AddSingleton<IMeasurementRepository>(
    _ => new SqliteMeasurementRepository(connectionString));

builder.Services.AddTransient<RecordMeasurementService>();
builder.Services.AddTransient<GetHistoryService>();

var app = builder.Build();

await app.Services.GetRequiredService<SqliteDatabaseInitializer>().InitializeAsync();

app.UseSwagger();
app.UseSwaggerUI();


app.MapGet("/", () => Results.Redirect("/swagger"));


app.MapPost("/api/measurements",
    async (RecordMeasurementRequest request, RecordMeasurementService service) =>
{
    var measurement = await service.ExecuteAsync(
        new RecordMeasurementCommand(
            request.SensorId,
            request.Type,
            request.Value,
            request.Timestamp));

    return Results.Created(
        $"/api/measurements/{measurement.Id}",
        MeasurementResponse.From(measurement));
});


app.MapGet("/api/sensors/{sensorId:guid}/measurements",
    async (Guid sensorId, DateTime from, DateTime to, GetHistoryService service) =>
{
    var items = await service.ExecuteAsync(sensorId, from, to);
    return Results.Ok(items.Select(MeasurementResponse.From));
});

app.Run();