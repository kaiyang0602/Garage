using Garage.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Garage.Data.Configurations;

public sealed class ParkingSpotEntityConfiguration : IEntityTypeConfiguration<ParkingSpotEntity>
{
    public void Configure(EntityTypeBuilder<ParkingSpotEntity> builder)
    {
        builder.ToTable("ParkingSpots");
        builder.HasKey(parkingSpot => parkingSpot.Id);
        builder.Property(parkingSpot => parkingSpot.SpotId).IsRequired().HasMaxLength(20);
        builder.Property(parkingSpot => parkingSpot.SpotNumber).IsRequired().HasMaxLength(20);
        builder.Property(parkingSpot => parkingSpot.Status).HasConversion<string>().IsRequired().HasMaxLength(20);
        builder.Property(parkingSpot => parkingSpot.SpotSize).HasConversion<string>().IsRequired().HasMaxLength(20);
        builder.Property(parkingSpot => parkingSpot.HourlyRate).HasPrecision(10, 2);
        builder.HasOne(parkingSpot => parkingSpot.Bay)
            .WithMany(bay => bay.ParkingSpots)
            .HasForeignKey(parkingSpot => parkingSpot.BayEntityId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasIndex(parkingSpot => parkingSpot.SpotId).IsUnique();
        builder.HasIndex(parkingSpot => new { parkingSpot.BayEntityId, parkingSpot.SpotNumber }).IsUnique();
        builder.HasIndex(parkingSpot => new { parkingSpot.Status, parkingSpot.SpotSize, parkingSpot.HasEvCharger });
    }
}