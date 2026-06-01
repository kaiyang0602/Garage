using Garage.Data;
using Garage.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Garage.Tests.Fixtures;

public sealed class GarageApiFactory : WebApplicationFactory<Program>
{
    private readonly IClock? clock;

    public GarageApiFactory(IClock? clock = null)
    {
        this.clock = clock;
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        var databaseName = $"garage-tests-{Guid.NewGuid():N}";

        builder.UseEnvironment("Testing");
        builder.ConfigureAppConfiguration((_, configurationBuilder) =>
        {
            configurationBuilder.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["DatabaseProvider"] = "InMemory",
                ["InMemoryDatabaseName"] = databaseName,
            });
        });

        builder.ConfigureServices(services =>
        {
            services.RemoveAll<DbContextOptions<GarageDbContext>>();
            services.RemoveAll<GarageDbContext>();
            services.RemoveAll<IDbContextOptionsConfiguration<GarageDbContext>>();
            services.AddDbContext<GarageDbContext>(options => options.UseInMemoryDatabase(databaseName));

            if (clock is not null)
            {
                services.RemoveAll<IClock>();
                services.AddSingleton(clock);
            }

            using var serviceProvider = services.BuildServiceProvider();
            using var scope = serviceProvider.CreateScope();
            scope.ServiceProvider.GetRequiredService<GarageDbContext>().Database.EnsureCreated();
        });
    }
}

public sealed class MutableClock : IClock
{
    public MutableClock(DateTimeOffset utcNow)
    {
        UtcNow = utcNow;
    }

    public DateTimeOffset UtcNow { get; set; }
}