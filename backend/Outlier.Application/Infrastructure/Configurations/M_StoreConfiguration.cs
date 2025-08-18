using Codehard.Infrastructure.EntityFramework;
using Outlier.Application.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace Outlier.Application.Infrastructure.Configurations;

public class StoreConfiguration : EntityTypeConfigurationBase<Store>
{
    protected override void EntityConfigure(EntityTypeBuilder<Store> builder)
    {
        builder.ToTable("M_Store");

        builder.HasKey(b => b.Id);

        builder.Property(b => b.Id)
               .HasConversion(new StoreId.EfCoreValueConverter())
               .IsRequired();

        builder.Property(b => b.Sequence)
               .IsRequired();

        builder.Property(b => b.Name)
               .IsRequired();

        builder.Property(b => b.Code)
               .IsRequired();

        builder.OwnsAuditableEntity();
    }
}