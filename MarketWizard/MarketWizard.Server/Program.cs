var builder = WebApplication.CreateBuilder(args);

// Add service defaults & Aspire client integrations.
builder.AddServiceDefaults();

// Add services to the container.
builder.Services.AddProblemDetails();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services
    .AddGraphQLServer()
    .AddQueryType<WeatherQueries>()
    .AddMutationType<WeatherMutations>();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}


var api = app.MapGroup("/api");
api.MapGet("weatherforecast", () =>
    WeatherForecastGenerator.Generate())
    .WithName("GetWeatherForecast");

app.MapGraphQL();
app.MapDefaultEndpoints();

app.UseFileServer();

app.Run();

public class WeatherQueries
{
    public WeatherForecast[] GetWeatherForecast() => WeatherForecastGenerator.Generate();
}

public class WeatherMutations
{
    public WeatherForecast[] GenerateWeatherForecast() => WeatherForecastGenerator.Generate();
}

public sealed record WeatherForecast(DateOnly Date, int TemperatureC, string Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}

public static class WeatherForecastGenerator
{
    private static readonly string[] Summaries =
        ["Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"];

    public static WeatherForecast[] Generate() =>
        Enumerable.Range(1, 5).Select(index =>
                new WeatherForecast(
                    DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                    Random.Shared.Next(-20, 55),
                    Summaries[Random.Shared.Next(Summaries.Length)]))
            .ToArray();
}