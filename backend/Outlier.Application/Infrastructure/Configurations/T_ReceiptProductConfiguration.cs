using Codehard.Infrastructure.EntityFramework;
using Outlier.Application.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace Outlier.Application.Infrastructure.Configurations;

public class ReceiptProductConfiguration : EntityTypeConfigurationBase<ReceiptProduct>
{
       protected override void EntityConfigure(EntityTypeBuilder<ReceiptProduct> builder)
       {
              builder.ToTable("T_ReceiptProduct");

              builder.HasKey(b => b.Id);

              builder.Property(b => b.Id)
                     .HasConversion(new ReceiptProductId.EfCoreValueConverter())
                     .IsRequired();

              builder.Property(b => b.ReceiptId)
                     .HasConversion(new ReceiptId.EfCoreValueConverter())
                     .IsRequired();

              builder.Property(b => b.ProductId)
                     .HasConversion(new ProductId.EfCoreValueConverter())
                     .IsRequired();

              builder.Property(b => b.Quantity)
                     .IsRequired();

              builder.Property(b => b.UnitPrice)
                     .HasPrecision(18, 2)
                     .IsRequired();

              builder.Property(b => b.Total)
                     .HasPrecision(18, 2)
                     .IsRequired();

              builder.Property(b => b.Discount)
                     .HasPrecision(18, 2);

              builder.Property(b => b.NetTotal)
                     .HasPrecision(18, 2)
                     .IsRequired();

              builder.Property(b => b.UOMId)
                     .HasConversion(new UOMId.EfCoreValueConverter())
                     .IsRequired();

              builder.Property(b => b.Remark);

              builder.OwnsAuditableEntity();

              builder.HasOne(b => b.Product)
                     .WithMany()
                     .HasForeignKey(rp => rp.ProductId)
                     .OnDelete(DeleteBehavior.Restrict);

              builder.HasOne(b => b.UOM)
                     .WithMany()
                     .HasForeignKey(b => b.UOMId)
                     .OnDelete(DeleteBehavior.Restrict);
       }
}