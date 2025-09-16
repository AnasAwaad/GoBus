using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Data.Configurations;
public class BusConfigurations : IEntityTypeConfiguration<Bus>
{
    public void Configure(EntityTypeBuilder<Bus> builder)
    {
        builder.HasKey(b => b.Id);

        builder.Property(b => b.Number)
            .IsRequired();

        builder.Property(b => b.Capacity)
            .IsRequired();

        builder.Property(b => b.Available)
            .IsRequired();

        builder.Property(b => b.CurrentBranch)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(b => b.Model)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(b => b.Year)
            .IsRequired()
            .HasMaxLength(4);

        builder.HasOne(x => x.BusCategory)
                .WithMany(x => x.Buses)
                .HasForeignKey(x => x.BusCategoryId)
                .IsRequired();

        builder.HasOne(x => x.Driver)
            .WithMany(x => x.Buses)
            .HasForeignKey(x => x.DriverId)
            .IsRequired();

        builder.HasMany(x => x.Trips)
            .WithOne(x => x.Bus)
            .HasForeignKey(x => x.BusId)
            .IsRequired();

        builder.ToTable("Buses");
    }
}
