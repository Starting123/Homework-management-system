using Codehard.Infrastructure.EntityFramework;
using Outlier.Application.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Outlier.Application.Entities.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace Outlier.Application.Infrastructure.Configurations;

public class UserConfiguration : EntityTypeConfigurationBase<User>
{
       protected override void EntityConfigure(EntityTypeBuilder<User> builder)
       {
              builder.ToTable("M_User");

              builder.HasKey(b => b.Id);

              builder.Property(b => b.Id)
                     .HasConversion(new UserId.EfCoreValueConverter())
                     .IsRequired();

              builder.Property(b => b.LineUserId)
                     .HasConversion(new LineUserId.EfCoreValueConverter())
                     .IsRequired();

              builder.Property(b => b.LineDisplayName);

              builder.Property(b => b.LinePictureUrl);

              builder.Property(b => b.FirstName);

              builder.Property(b => b.LastName);

              builder.Property(b => b.Tel)
                     .HasConversion(new Tel.EfCoreValueConverter());

              builder.Property(b => b.Address);

              builder.Property(b => b.ProvinceId)
                     .HasConversion(new ProvinceId.EfCoreValueConverter());

              builder.Property(b => b.DistrictId)
                     .HasConversion(new DistrictId.EfCoreValueConverter());

              builder.Property(b => b.SubDistrictId)
                     .HasConversion(new SubDistrictId.EfCoreValueConverter());

              builder.Property(b => b.ZipCode)
                     .HasConversion(new ZipCode.EfCoreValueConverter());

              builder.Property(b => b.Registered)
                     .IsRequired();

              builder.Property(b => b.Active)
                     .IsRequired();

              builder.Property(b => b.Cancelled)
                     .IsRequired();

              builder.Property(b => b.Consent1)
                     .IsRequired();

              builder.Property(b => b.Consent2)
                     .IsRequired();

              builder.Property(b => b.Points)
                     .IsRequired();

              builder.OwnsAuditableEntity();

              builder.HasOne(b => b.Province)
                     .WithMany()
                     .HasForeignKey(b => b.ProvinceId)
                     .OnDelete(DeleteBehavior.Restrict);

              builder.HasOne(b => b.District)
                     .WithMany()
                     .HasForeignKey(b => b.DistrictId)
                     .OnDelete(DeleteBehavior.Restrict);

              builder.HasOne(b => b.SubDistrict)
                     .WithMany()
                     .HasForeignKey(b => b.SubDistrictId)
                     .OnDelete(DeleteBehavior.Restrict);
       }
}