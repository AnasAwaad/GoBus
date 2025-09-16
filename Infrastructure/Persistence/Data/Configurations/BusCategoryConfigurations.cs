using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Data.Configurations;
public class BusCategoryConfigurations : IEntityTypeConfiguration<BusCategory>
{
    public void Configure(EntityTypeBuilder<BusCategory> builder)
    {
        builder.HasKey(bc => bc.Id);

        builder.Property(bc => bc.Name)
            .IsRequired()
            .HasMaxLength(100);



        builder.ToTable("BusCategories");
    }
}