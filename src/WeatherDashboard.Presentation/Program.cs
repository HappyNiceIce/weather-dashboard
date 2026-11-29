using System.Text.Json.Serialization;
using WeatherDashboard.Application;
using WeatherDashboard.Domain;
using WeatherDashboard.Infrastructure;
using WeatherDashboard.Presentation;

var builder = WebApplication.CreateBuilder(args);

// Відносний шлях до БД з appsettings.json рахуємо від папки проєкту.
Directory.SetCurrentDirectory(builder.Environment.ContentRootPath);

// --- Composition root: конфігурація та залежності ---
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
builder.Services.AddTransient<GetMeasurementByIdService>();

var app = builder.Build();

await app.Services.GetRequiredService<SqliteDatabaseInitializer>().InitializeAsync();

// --- Обробка помилок: винятки -> зрозумілі HTTP-відповіді ---
app.Use(async (context, next) =>
{
    var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();

    try
    {
        await next();
    }
    catch (DomainException ex)
    {
        await WriteError(context, StatusCodes.Status400BadRequest, ex.Message);
    }
    catch (NotFoundException ex)
    {
        await WriteError(context, StatusCodes.Status404NotFound, ex.Message);
    }
    catch (DataAccessException ex)
    {
        // Деталі (SQL, шлях до БД) потрапляють лише в лог, користувач їх не бачить.
        logger.LogError(ex, "Data access error");
        await WriteError(context, StatusCodes.Status500InternalServerError,
            "A data access error occurred.");
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Unexpected error");
        await WriteError(context, StatusCodes.Status500InternalServerError,
            "An unexpected error occurred.");
    }
});

app.UseSwagger();
app.UseSwaggerUI();

// --- Endpoints ---
app.MapGet("/", () => Results.Redirect("/swagger"));

// FR-02, FR-07: записати вимірювання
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

// Знайти одне вимірювання за id
app.MapGet("/api/measurements/{id:guid}",
    async (Guid id, GetMeasurementByIdService service) =>
{
    var measurement = await service.ExecuteAsync(id);
    return Results.Ok(MeasurementResponse.From(measurement));
});

// FR-03, FR-04: історія вимірювань сенсора за діапазоном дат
app.MapGet("/api/sensors/{sensorId:guid}/measurements",
    async (Guid sensorId, DateTime from, DateTime to, GetHistoryService service) =>
{
    var items = await service.ExecuteAsync(sensorId, from, to);
    return Results.Ok(items.Select(MeasurementResponse.From));
});

app.Run();

static async Task WriteError(HttpContext context, int statusCode, string message)
{
    context.Response.StatusCode = statusCode;
    await context.Response.WriteAsJsonAsync(new { error = message });
}