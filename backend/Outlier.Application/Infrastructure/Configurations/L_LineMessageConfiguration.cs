using Codehard.Infrastructure.EntityFramework;
using Outlier.Application.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Microsoft.EntityFrameworkCore;

namespace Outlier.Application.Infrastructure.Configurations;

public class LineMessageConfiguration : EntityTypeConfigurationBase<LineMessage>
{
       protected override void EntityConfigure(EntityTypeBuilder<LineMessage> builder)
       {
              builder.ToTable("L_LineMessage");

              builder.HasKey(b => b.Id);

              builder.Property(b => b.Id)
                     .HasConversion(new LineMessageId.EfCoreValueConverter())
                     .IsRequired();

              builder.Property(b => b.UserId)
                     .HasConversion(new UserId.EfCoreValueConverter())
                     .IsRequired();

              builder.Property(b => b.LineUserId)
                     .HasConversion(new LineUserId.EfCoreValueConverter())
                     .IsRequired();

              builder.Property(b => b.Topic)
                     .IsRequired();

              builder.Property(b => b.Detail)
                     .IsRequired();

              builder.Property(b => b.IncomingMessage)
                     .IsRequired();

              builder.Property(b => b.Status)
                     .HasConversion(new EnumToStringConverter<LineMessageStatus>());

              builder.OwnsAuditableEntity();

              builder.HasOne(b => b.User)
                     .WithMany()
                     .HasForeignKey(b => b.UserId)
                     .OnDelete(DeleteBehavior.Cascade);
       }
}