using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Data.Configurations;
public class StartBranchConfigurations : IEntityTypeConfiguration<StartBranch>
{
    public void Configure(EntityTypeBuilder<StartBranch> builder)
    {
        builder.HasKey(eb => eb.Id);

        builder.Property(eb => eb.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(eb => eb.Address)
            .HasMaxLength(200);

        builder.Property(x => x.Phone)
            .HasMaxLength(15)
            .IsRequired();

        builder.ToTable("StartBranches");
    }
}