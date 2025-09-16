using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Data.Configurations;
public class ReservationConfigurations : IEntityTypeConfiguration<Reservation>
{
    public void Configure(EntityTypeBuilder<Reservation> builder)
    {
        builder.Property(x => x.Quantity)
            .IsRequired();

        builder.Property(x => x.Price)
           .HasColumnType("decimal(18,2)")
           .IsRequired();

        builder.Property(x => x.TotalPrice)
           .HasColumnType("decimal(18,2)")
           .IsRequired();

        builder.Property(x => x.Date)
           .HasColumnType("datetime");

        builder.HasOne(x => x.User)
            .WithMany(x => x.Reservations)
            .HasForeignKey(x => x.UserId)
            .IsRequired();

        builder.HasOne(x => x.Trip)
            .WithMany(x => x.Reservations)
            .HasForeignKey(x => x.TripId)
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired();

        builder.ToTable("Reservations");
    }
}