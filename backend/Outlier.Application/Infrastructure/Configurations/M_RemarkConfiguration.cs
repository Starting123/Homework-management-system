using Codehard.Infrastructure.EntityFramework;
using Outlier.Application.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace Outlier.Application.Infrastructure.Configurations;

public class RemarkConfiguration : EntityTypeConfigurationBase<Remark>
{
    protected override void EntityConfigure(EntityTypeBuilder<Remark> builder)
    {
        builder.ToTable("M_Remark");

        builder.HasKey(b => b.Id);

        builder.Property(b => b.Id)
               .HasConversion(new RemarkId.EfCoreValueConverter())
               .IsRequired();

        builder.Property(b => b.No)
               .IsRequired();

        builder.Property(b => b.Name)
               .IsRequired();

        builder.Property(b => b.Status)
               .IsRequired();

        builder.OwnsAuditableEntity();
    }
}