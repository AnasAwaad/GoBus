using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Data.Configurations;
public class PublicActivityConfigurations : IEntityTypeConfiguration<PublicActivity>
{
    public void Configure(EntityTypeBuilder<PublicActivity> builder)
    {
        builder.HasKey(pa => pa.Id);

        builder.Property(pa => pa.Title)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(pa => pa.Description)
            .HasMaxLength(500);

        builder.Property(pa => pa.ImageURL)
            .IsRequired()
            .HasMaxLength(200);

        builder.HasOne(x => x.Destination)
            .WithMany(x => x.PublicActivities)
            .HasForeignKey(x => x.DestinationId)
            .IsRequired();

        builder.ToTable("PublicActivities");
    }
}