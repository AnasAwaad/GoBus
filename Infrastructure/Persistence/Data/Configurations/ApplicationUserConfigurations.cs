using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Data.Configurations;
public class ApplicationUserConfigurations : IEntityTypeConfiguration<ApplicationUser>
{
    public void Configure(EntityTypeBuilder<ApplicationUser> builder)
    {

        builder.Property(x => x.FirstName)
            .HasMaxLength(15)
            .IsRequired();

        builder.Property(x => x.LastName)
           .HasMaxLength(20)
           .IsRequired();

        builder.Property(x => x.Blocked)
           .IsRequired();

        builder.OwnsMany(x=>x.RefreshTokens)
            .ToTable("RefreshTokens")
            .WithOwner()
            .HasForeignKey("UserId");
    }
}