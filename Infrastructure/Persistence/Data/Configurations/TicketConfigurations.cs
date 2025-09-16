using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Data.Configurations;
public class TicketConfigurations : IEntityTypeConfiguration<Ticket>
{
    public void Configure(EntityTypeBuilder<Ticket> builder)
    {
        builder.HasKey(t => t.Id);

        builder.Property(t => t.SeatNumber)
            .IsRequired();

        builder.HasOne(x => x.Reservation)
            .WithMany(x => x.Tickets)
            .HasForeignKey(x => x.ReservationId)
            .IsRequired();

        builder.ToTable("Tickets");
    }
}