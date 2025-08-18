using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using homework.application.Entities;

namespace homework.application.Infrastructure.Configurations;

public class HomeWorkFilesConfiguration : IEntityTypeConfiguration<HomeWorkFiles>
{
    public void Configure(EntityTypeBuilder<HomeWorkFiles> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();

        builder.Property(x => x.FileName)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(x => x.FilePath)
            .HasMaxLength(500);

        builder.Property(x => x.FileType)
            .HasMaxLength(100);

        builder.Property(x => x.FileSize)
            .IsRequired();

        builder.Property(x => x.HomeWorkId)
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.Property(x => x.IsActive)
            .IsRequired();

        builder.HasOne(x => x.HomeWork)
            .WithMany(x => x.HomeWorkFiles)
            .HasForeignKey(x => x.HomeWorkId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
