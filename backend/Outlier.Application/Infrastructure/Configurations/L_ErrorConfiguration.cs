using Codehard.Infrastructure.EntityFramework;
using Outlier.Application.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Outlier.Application.Infrastructure.Configurations;

public class ErrorConfiguration : EntityTypeConfigurationBase<Error>
{
       protected override void EntityConfigure(EntityTypeBuilder<Error> builder)
       {
              builder.ToTable("L_Error");

              builder.HasKey(b => b.Id);

              builder.Property(b => b.Id)
                     .HasConversion(new ErrorId.EfCoreValueConverter())
                     .IsRequired();

              builder.Property(b => b.UserId)
                     .HasConversion(new UserId.EfCoreValueConverter());

              builder.Property(b => b.Site)
                     .HasConversion(new EnumToStringConverter<ErrorSite>());

              builder.Property(b => b.Message)
                     .IsRequired();

              builder.Property(b => b.Stack);

              builder.Property(b => b.StatusCode);

              builder.Property(b => b.Path);

              builder.Property(b => b.Detail)
                     .HasColumnType("jsonb");

              builder.OwnsAuditableEntity();

              builder.HasOne(b => b.User)
                     .WithMany()
                     .HasForeignKey(b => b.UserId)
                     .OnDelete(DeleteBehavior.Cascade);
       }
}