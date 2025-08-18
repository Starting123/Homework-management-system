using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Outlier.Application.Entities;

namespace Outlier.Application.Infrastructure.Configurations;

public class M_WinnerConfiguration : IEntityTypeConfiguration<M_Winner>
{
    public void Configure(EntityTypeBuilder<M_Winner> builder)
    {
        builder.ToTable("M_Winner");

        builder.HasKey(w => w.Id);

        builder.Property(w => w.Id)
            .ValueGeneratedOnAdd()
            .HasConversion(
                v => v.Value,
                v => WinnerId.From(v));

        builder.Property(w => w.UserId)
            .IsRequired();

        builder.Property(w => w.UserId)
            .HasConversion(new UserId.EfCoreValueConverter());

        builder.Property(w => w.SendLineStatus)
            .IsRequired()
            .HasDefaultValue(LineStatus.Pending);

        builder.Property(w => w.IsConfirmedDuo)
            .IsRequired(false);

        builder.Property(w => w.IsConfirmedGroup)
            .IsRequired(false);

        builder.Property(w => w.TypeWinner)
            .IsRequired(false);

        builder.HasOne(w => w.User)
            .WithOne(u => u.Winner)
            .HasForeignKey<M_Winner>(w => w.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.OwnsAuditableEntity();
    }

}