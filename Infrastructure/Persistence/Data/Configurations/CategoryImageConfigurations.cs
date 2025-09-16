using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Data.Configurations;
public class CategoryImageConfigurations : IEntityTypeConfiguration<CategoryImage>
{
    public void Configure(EntityTypeBuilder<CategoryImage> builder)
    {
        builder.HasKey(ci => ci.Id);

        builder.Property(ci => ci.ImageURL)
            .IsRequired()
            .HasMaxLength(200);

        builder.HasOne(x => x.BusCategory)
                .WithMany(x => x.CategoryImages)
                .HasForeignKey(x => x.BusCategoryId)
                .IsRequired();

        builder.ToTable("CategoryImages");

    }
}