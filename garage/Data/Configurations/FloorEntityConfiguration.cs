using Garage.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Garage.Data.Configurations;

public sealed class FloorEntityConfiguration : IEntityTypeConfiguration<FloorEntity>
{
    public void Configure(EntityTypeBuilder<FloorEntity> builder)
    {
        builder.ToTable("Floors");
        builder.HasKey(floor => floor.Id);
        builder.Property(floor => floor.Name).IsRequired().HasMaxLength(20);
        builder.HasIndex(floor => floor.Name).IsUnique();
    }
}