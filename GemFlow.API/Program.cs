
using GemFlow.Infrastructure.Data;
using GemFlow.Infrastructure.Repositories;
using GemFlow.Core.Interfaces;
using GemFlow.Services.Gemstones;
using GemFlow.Services.Inventory;
using GemFlow.Services.GemstoneBatches;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Configure database connection
builder.Services.AddDbContext<GemFlowDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("GemFlowConnection")));

// Register GemFlow services and repositories
builder.Services.AddScoped<IGemstoneRepository, GemstoneRepository>();
builder.Services.AddScoped<IGemstoneService, GemstoneService>();

builder.Services.AddScoped<IInventoryTransactionRepository, InventoryTransactionRepository>();
builder.Services.AddScoped<InventoryTransactionService>();

// Register Gemstone Batch services and repositories
builder.Services.AddScoped<IGemstoneBatchRepository, GemstoneBatchRepository>();
builder.Services.AddScoped<GemstoneBatchService>();

// Add controllers and handle circular references
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler =
            ReferenceHandler.IgnoreCycles;
    });

builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapControllers();

// Weather Forecast
var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild",
    "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast = Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast(
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();

    return forecast;
})
.WithName("GetWeatherForecast");

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
