using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using homework.application.Entities;

namespace homework.application.Infrastructure.Configurations;

public class HomeWorkConfiguration : IEntityTypeConfiguration<HomeWork>
{
    public void Configure(EntityTypeBuilder<HomeWork> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.Description)
            .HasMaxLength(500);

        builder.Property(x => x.Sequence)
            .IsRequired();

        builder.Property(x => x.SubjectId)
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.Property(x => x.IsActive)
            .IsRequired();

        builder.HasOne(x => x.Subject)
            .WithMany()
            .HasForeignKey(x => x.SubjectId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.HomeWorkFiles)
            .WithOne(x => x.HomeWork)
            .HasForeignKey(x => x.HomeWorkId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(x => x.Choices)
            .WithOne(x => x.HomeWork)
            .HasForeignKey(x => x.HomeWorkId)
            .OnDelete(DeleteBehavior.Cascade);  
    }
}
