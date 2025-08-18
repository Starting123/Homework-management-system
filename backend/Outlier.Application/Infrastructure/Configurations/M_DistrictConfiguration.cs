using Codehard.Infrastructure.EntityFramework;
using Outlier.Application.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace Outlier.Application.Infrastructure.Configurations;

public class DistrictConfiguration : EntityTypeConfigurationBase<District>
{
    protected override void EntityConfigure(EntityTypeBuilder<District> builder)
    {
        builder.ToTable("M_District");

        builder.HasKey(b => b.Id);

        builder.Property(b => b.Id)
               .HasConversion(new DistrictId.EfCoreValueConverter())
               .IsRequired();

        builder.Property(b => b.ProvinceId)
               .IsRequired();

        builder.Property(b => b.NameTh)
               .IsRequired();

        builder.Property(b => b.NameEn)
               .IsRequired();

        builder.OwnsAuditableEntity();

        builder.HasOne(b => b.Province)
               .WithMany()
               .HasForeignKey(b => b.ProvinceId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}