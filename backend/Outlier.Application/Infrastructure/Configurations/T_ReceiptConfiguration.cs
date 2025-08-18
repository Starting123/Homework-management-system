using Codehard.Infrastructure.EntityFramework;
using Outlier.Application.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace Outlier.Application.Infrastructure.Configurations;

public class ReceiptConfiguration : EntityTypeConfigurationBase<Receipt>
{
       protected override void EntityConfigure(EntityTypeBuilder<Receipt> builder)
       {
              builder.ToTable("T_Receipt");

              builder.HasKey(b => b.Id);

              builder.Property(b => b.Id)
                     .HasConversion(new ReceiptId.EfCoreValueConverter())
                     .IsRequired();

              builder.Property(b => b.UserId)
                     .HasConversion(new UserId.EfCoreValueConverter())
                     .IsRequired();

              builder.Property(b => b.ReceiptNo);

              builder.Property(b => b.StoreId)
                     .HasConversion(new StoreId.EfCoreValueConverter())
                     .IsRequired();

              builder.Property(b => b.Status)
                     .IsRequired();

              builder.Property(b => b.Date);

              builder.Property(b => b.RemarkId)
                     .HasConversion(new RemarkId.EfCoreValueConverter());

              builder.Property(b => b.OtherRemark);

              builder.Property(b => b.Points);

              builder.Property(b => b.Total)
                     .HasPrecision(18, 2)
                     .IsRequired();

              builder.Property(b => b.Discount)
                     .HasPrecision(18, 2);

              builder.Property(b => b.NetTotal)
                     .HasPrecision(18, 2)
                     .IsRequired();

              builder.OwnsAuditableEntity();

              builder.HasOne(b => b.User)
                     .WithMany(b => b.Receipt)
                     .HasForeignKey(b => b.UserId)
                     .OnDelete(DeleteBehavior.Cascade);


              builder.HasOne(b => b.Store)
                     .WithMany()
                     .HasForeignKey(b => b.StoreId)
                     .OnDelete(DeleteBehavior.Cascade);

              builder.HasOne(b => b.Remark)
                     .WithMany()
                     .HasForeignKey(b => b.RemarkId)
                     .OnDelete(DeleteBehavior.Cascade);

              builder.HasMany(b => b.ReceiptImage)
                     .WithOne()
                     .HasForeignKey(b => b.ReceiptId)
                     .OnDelete(DeleteBehavior.Cascade);

              builder.HasMany(b => b.ReceiptProduct)
                     .WithOne()
                     .HasForeignKey(b => b.ReceiptId)
                     .OnDelete(DeleteBehavior.Cascade);
       }
}