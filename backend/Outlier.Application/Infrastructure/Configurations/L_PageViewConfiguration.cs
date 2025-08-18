using Codehard.Infrastructure.EntityFramework;
using Outlier.Application.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace Outlier.Application.Infrastructure.Configurations;

public class PageViewConfiguration : EntityTypeConfigurationBase<PageView>
{
       protected override void EntityConfigure(EntityTypeBuilder<PageView> builder)
       {
              builder.ToTable("L_PageView");

              builder.HasKey(b => b.Id);

              builder.Property(b => b.Id)
                     .HasConversion(new PageViewId.EfCoreValueConverter())
                     .IsRequired();

              builder.Property(b => b.UserId)
                     .HasConversion(new UserId.EfCoreValueConverter());

              builder.Property(b => b.Path)
                     .IsRequired();

              builder.OwnsAuditableEntity();

              builder.HasOne(b => b.User)
                     .WithMany()
                     .HasForeignKey(b => b.UserId)
                     .OnDelete(DeleteBehavior.Cascade);
       }
}