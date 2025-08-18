using Codehard.Infrastructure.EntityFramework;
using Outlier.Application.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace Outlier.Application.Infrastructure.Configurations;

public class ReceiptImageConfiguration : EntityTypeConfigurationBase<ReceiptImage>
{
    protected override void EntityConfigure(EntityTypeBuilder<ReceiptImage> builder)
    {
        builder.ToTable("T_ReceiptImage");

        builder.HasKey(b => b.Id);

        builder.Property(b => b.Id)
               .HasConversion(new ReceiptImageId.EfCoreValueConverter())
               .IsRequired();

        builder.Property(b => b.ReceiptId)
               .HasConversion(new ReceiptId.EfCoreValueConverter())
               .IsRequired();

        builder.Property(b => b.FileName)
               .IsRequired();

        builder.Property(b => b.ImagePath)
               .IsRequired();

        builder.OwnsAuditableEntity();

        builder.HasOne(b => b.Receipt)
               .WithMany(b => b.ReceiptImage)
               .HasForeignKey(b => b.ReceiptId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}