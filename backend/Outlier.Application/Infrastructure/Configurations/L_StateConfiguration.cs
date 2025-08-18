using Codehard.Infrastructure.EntityFramework;
using Outlier.Application.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace Outlier.Application.Infrastructure.Configurations;

public class StateViewConfiguration : EntityTypeConfigurationBase<State>
{
       protected override void EntityConfigure(EntityTypeBuilder<State> builder)
       {
              builder.ToTable("L_State");

              builder.HasKey(b => b.Id);

              builder.Property(b => b.Id)
                     .HasConversion(new StateId.EfCoreValueConverter())
                     .IsRequired();

              builder.Property(b => b.UserId)
                     .HasConversion(new UserId.EfCoreValueConverter())
                     .IsRequired();

              builder.Property(b => b.Value)
                     .IsRequired();

              builder.Property(b => b.Os);

              builder.OwnsAuditableEntity();

              builder.HasOne(b => b.User)
                     .WithMany()
                     .HasForeignKey(b => b.UserId)
                     .OnDelete(DeleteBehavior.Cascade);
       }
}