using Carter;
using Garage.Data;
using Garage.Services;
using Garage.Validation;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);
var databaseProvider = builder.Configuration["DatabaseProvider"];

builder.Services.AddCarter();
builder.Services.AddOpenApi();
builder.Services.AddValidatorsFromAssemblyContaining<CreateFloorRequestValidator>();
builder.Services.AddSingleton<IClock, SystemClock>();

if (string.Equals(databaseProvider, "InMemory", StringComparison.OrdinalIgnoreCase))
{
    builder.Services.AddDbContext<GarageDbContext>(options =>
        options.UseInMemoryDatabase(builder.Configuration["InMemoryDatabaseName"] ?? "garage-tests"));
}
else
{
    builder.Services.AddDbContext<GarageDbContext>(options =>
        options.UseSqlite(builder.Configuration.GetConnectionString("GarageDatabase") ?? "Data Source=garage.db"));
}

builder.Services.AddScoped<IGarageLayoutService, GarageLayoutService>();
builder.Services.AddScoped<IParkingSpotManagementService, ParkingSpotManagementService>();
builder.Services.AddScoped<ICarTrackingService, CarTrackingService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference("/scalar");
}

if (!app.Environment.IsEnvironment("Testing"))
{
    using var scope = app.Services.CreateScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<GarageDbContext>();
    dbContext.Database.Migrate();
    GarageDbSeeder.Seed(dbContext);
}

app.MapCarter();

app.Run();

public partial class Program;
