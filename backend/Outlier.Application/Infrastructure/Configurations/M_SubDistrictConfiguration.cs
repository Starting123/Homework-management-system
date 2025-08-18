using Codehard.Infrastructure.EntityFramework;
using Outlier.Application.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Outlier.Application.Entities.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace Outlier.Application.Infrastructure.Configurations;

public class SubDistrictConfiguration : EntityTypeConfigurationBase<SubDistrict>
{
    protected override void EntityConfigure(EntityTypeBuilder<SubDistrict> builder)
    {
        builder.ToTable("M_SubDistrict");

        builder.HasKey(b => b.Id);

        builder.Property(b => b.Id)
               .HasConversion(new SubDistrictId.EfCoreValueConverter())
               .IsRequired();

        builder.Property(b => b.DistrictId)
               .IsRequired();

        builder.Property(b => b.NameTh)
               .IsRequired();

        builder.Property(b => b.NameEn)
               .IsRequired();

        builder.Property(b => b.ZipCode)
               .HasConversion(new ZipCode.EfCoreValueConverter())
               .IsRequired();

        builder.OwnsAuditableEntity();

        builder.HasOne(b => b.District)
               .WithMany()
               .HasForeignKey(b => b.DistrictId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}