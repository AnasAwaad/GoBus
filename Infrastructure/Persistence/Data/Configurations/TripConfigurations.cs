using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Data.Configurations;
public class TripConfigurations : IEntityTypeConfiguration<Trip>
{
    public void Configure(EntityTypeBuilder<Trip> builder)
    {
        builder.HasKey(t => t.Id);

        builder.Property(t => t.BusId)
            .IsRequired();

        builder.Property(t => t.StartBranchId)
            .IsRequired();

        builder.Property(t => t.EndBranchId)
            .IsRequired();

        builder.Property(t => t.DepartureDate)
            .IsRequired();

        builder.Property(t => t.ArrivalDate)
            .IsRequired();

        builder.Property(x => x.Price)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.HasOne(x => x.StartBranch)
            .WithMany(x => x.Trips)
            .HasForeignKey(x => x.StartBranchId)
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired();

        builder.HasOne(x => x.EndBranch)
            .WithMany(x => x.Trips)
            .HasForeignKey(x => x.EndBranchId)
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired();

        builder.ToTable("Trips");
    }
}