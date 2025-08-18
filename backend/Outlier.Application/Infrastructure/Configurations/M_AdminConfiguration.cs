using Codehard.Infrastructure.EntityFramework;
using Outlier.Application.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace Outlier.Application.Infrastructure.Configurations;

public class AdminConfiguration : EntityTypeConfigurationBase<Admin>
{
    protected override void EntityConfigure(EntityTypeBuilder<Admin> builder)
    {
        builder.ToTable("M_Admin");

        builder.HasKey(b => b.Id);

        builder.Property(b => b.Id)
               .HasConversion(new AdminId.EfCoreValueConverter())
               .IsRequired();

        builder.Property(b => b.Username)
               .IsRequired();

        builder.Property(b => b.PasswordHash)
               .IsRequired();

        builder.Property(b => b.Salt)
               .IsRequired();

        builder.Property(b => b.RefreshToken);

        builder.Property(b => b.ExpireAt);

        builder.OwnsAuditableEntity();
    }
}