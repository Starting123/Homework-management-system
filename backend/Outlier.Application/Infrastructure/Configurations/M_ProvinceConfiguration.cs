using Codehard.Infrastructure.EntityFramework;
using Outlier.Application.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace Outlier.Application.Infrastructure.Configurations;

public class ProvinceConfiguration : EntityTypeConfigurationBase<Province>
{
    protected override void EntityConfigure(EntityTypeBuilder<Province> builder)
    {
        builder.ToTable("M_Province");

        builder.HasKey(b => b.Id);

        builder.Property(b => b.Id)
               .HasConversion(new ProvinceId.EfCoreValueConverter())
               .IsRequired();

        builder.Property(b => b.NameTh)
               .IsRequired();

        builder.Property(b => b.NameEn)
               .IsRequired();

        builder.OwnsAuditableEntity();
    }
}