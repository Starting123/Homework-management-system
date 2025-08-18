using Codehard.Infrastructure.EntityFramework;
using Outlier.Application.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace Outlier.Application.Infrastructure.Configurations;

public class UOMConfiguration : EntityTypeConfigurationBase<UOM>
{
    protected override void EntityConfigure(EntityTypeBuilder<UOM> builder)
    {
        builder.ToTable("M_UOM");

        builder.HasKey(b => b.Id);

        builder.Property(b => b.Id)
               .HasConversion(new UOMId.EfCoreValueConverter())
               .IsRequired();

        builder.Property(b => b.No)
               .IsRequired();

        builder.Property(b => b.Name)
               .IsRequired();

        builder.Property(b => b.Status)
               .IsRequired();

        builder.OwnsAuditableEntity();
    }
}