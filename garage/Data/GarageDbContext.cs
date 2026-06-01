using Garage.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Garage.Data;

public sealed class GarageDbContext : DbContext
{ 
    public GarageDbContext(DbContextOptions<GarageDbContext> options)
        : base(options)
    {
    }

    public DbSet<FloorEntity> Floors => Set<FloorEntity>();

    public DbSet<BayEntity> Bays => Set<BayEntity>();

    public DbSet<ParkingSpotEntity> ParkingSpots => Set<ParkingSpotEntity>();

    public DbSet<ParkingSessionEntity> ParkingSessions => Set<ParkingSessionEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(GarageDbContext).Assembly);
    }
}