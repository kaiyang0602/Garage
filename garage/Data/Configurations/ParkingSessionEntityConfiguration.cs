using Garage.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Garage.Data.Configurations;

public sealed class ParkingSessionEntityConfiguration : IEntityTypeConfiguration<ParkingSessionEntity>
{
    public void Configure(EntityTypeBuilder<ParkingSessionEntity> builder)
    {
        builder.ToTable("ParkingSessions");
        builder.HasKey(parkingSession => parkingSession.Id);
        builder.Property(parkingSession => parkingSession.LicensePlateNumber).IsRequired().HasMaxLength(20);
        builder.Property(parkingSession => parkingSession.CarSize).HasConversion<string>().IsRequired().HasMaxLength(20);
        builder.Property(parkingSession => parkingSession.TotalFee).HasPrecision(10, 2);
        builder.HasOne(parkingSession => parkingSession.ParkingSpot)
            .WithMany(parkingSpot => parkingSpot.ParkingSessions)
            .HasForeignKey(parkingSession => parkingSession.ParkingSpotEntityId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(parkingSession => parkingSession.CheckInTimestamp);
        builder.HasIndex(parkingSession => parkingSession.LicensePlateNumber);
        builder.HasIndex(parkingSession => new { parkingSession.LicensePlateNumber, parkingSession.CheckOutTimestamp }).IsUnique().HasFilter("\"CheckOutTimestamp\" IS NULL");
        builder.HasIndex(parkingSession => new { parkingSession.ParkingSpotEntityId, parkingSession.CheckOutTimestamp }).IsUnique().HasFilter("\"CheckOutTimestamp\" IS NULL");
    }
}