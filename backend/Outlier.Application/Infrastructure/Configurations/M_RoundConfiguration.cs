using Codehard.Infrastructure.EntityFramework;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Outlier.Application.Entities;

namespace Outlier.Application.Infrastructure.Configurations;

public class M_RoundConfiguration : EntityTypeConfigurationBase<M_Round>
{
    protected override void EntityConfigure(EntityTypeBuilder<M_Round> builder)
    {
        builder.ToTable("M_Round");

        builder.HasKey(r => r.Id);

        builder.Property(r => r.Id)
            .ValueGeneratedOnAdd()
            .HasConversion(
                v => v.Value,
                v => RoundId.From(v));

        builder.Property(r => r.RoundName)
            .IsRequired();

        builder.Property(r => r.StartDate)
            .IsRequired();

        builder.Property(r => r.EndDate)
            .IsRequired();
    }
}
