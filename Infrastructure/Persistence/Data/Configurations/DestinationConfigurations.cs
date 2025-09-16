using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Data.Configurations;
public class DestinationConfigurations : IEntityTypeConfiguration<Destination>
{
    public void Configure(EntityTypeBuilder<Destination> builder)
    {
        builder.HasKey(d => d.Id);

        builder.Property(d => d.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(d => d.ImageURL)
            .HasMaxLength(200);

        builder.HasMany(x => x.StartBranchs)
            .WithOne(x => x.Destination)
            .HasForeignKey(x => x.DestinationId)
            .IsRequired();

        builder.HasMany(x => x.EndBranchs)
            .WithOne(x => x.Destination)
            .HasForeignKey(x => x.DestinationId)
            .IsRequired();

        builder.ToTable("Destinations");
    }
}