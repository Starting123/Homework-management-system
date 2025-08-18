using Codehard.Infrastructure.EntityFramework;
using Outlier.Application.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace Outlier.Application.Infrastructure.Configurations;

public class ProductConfiguration : EntityTypeConfigurationBase<Product>
{
       protected override void EntityConfigure(EntityTypeBuilder<Product> builder)
       {
              builder.ToTable("M_Product");

              builder.HasKey(b => b.Id);

              builder.Property(b => b.Id)
                     .HasConversion(new ProductId.EfCoreValueConverter())
                     .IsRequired();

              builder.Property(b => b.No)
                     .IsRequired();

              builder.Property(b => b.Name)
                     .IsRequired();

              builder.Property(b => b.Price)
                     .HasPrecision(18, 2);

              builder.Property(b => b.IsLiquidFormula)
                     .IsRequired();

              builder.Property(b => b.IsSpecial)
                     .IsRequired();

              builder.Property(b => b.Status)
                     .IsRequired();

              builder.OwnsAuditableEntity();
       }
}