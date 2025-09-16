using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Data.Configurations;
public class ReportConfigurations : IEntityTypeConfiguration<Report>
{
    public void Configure(EntityTypeBuilder<Report> builder)
    {
        builder.HasKey(r => r.Id);

        builder.Property(r => r.MessageTitle)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(r => r.MessageContent)
            .IsRequired();

        builder.Property(r => r.ReservationNumber)
            .IsRequired();

        builder.HasOne(x => x.User)
            .WithMany(x => x.Reports)
            .HasForeignKey(x => x.UserId)
            .IsRequired();

        builder.ToTable("Reports");
    }
}