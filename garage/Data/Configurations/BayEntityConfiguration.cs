using Garage.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Garage.Data.Configurations;

public sealed class BayEntityConfiguration : IEntityTypeConfiguration<BayEntity>
{
    public void Configure(EntityTypeBuilder<BayEntity> builder)
    {
        builder.ToTable("Bays");
        builder.HasKey(bay => bay.Id);
        builder.Property(bay => bay.Name).IsRequired().HasMaxLength(20);
        builder.HasOne(bay => bay.Floor)
            .WithMany(floor => floor.Bays)
            .HasForeignKey(bay => bay.FloorEntityId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasIndex(bay => new { bay.FloorEntityId, bay.Name }).IsUnique();
    }
}