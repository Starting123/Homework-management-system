using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using homework.application.Entities;

namespace homework.application.Infrastructure.Configurations;

public class HomeWorkHistoryFileConfiguration : IEntityTypeConfiguration<HomeWorkHistoryFile>
{
    public void Configure(EntityTypeBuilder<HomeWorkHistoryFile> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();

        // Required properties
        builder.Property(x => x.FileName)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(x => x.FilePath)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(x => x.FileSize)
            .IsRequired();

        builder.Property(x => x.Category)
            .IsRequired();

        builder.Property(x => x.HomeWorkHistoryId)
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.Property(x => x.IsActive)
            .IsRequired();

        // Optional properties
        builder.Property(x => x.FileType)
            .HasMaxLength(100);

        // Relationships
        builder.HasOne(x => x.HomeWorkHistory)
            .WithMany(x => x.HistoryFiles)
            .HasForeignKey(x => x.HomeWorkHistoryId)
            .OnDelete(DeleteBehavior.Cascade);

        // Indexes for performance
        builder.HasIndex(x => x.HomeWorkHistoryId);
        builder.HasIndex(x => x.Category);
        builder.HasIndex(x => x.CreatedAt);
        builder.HasIndex(x => x.FileType);
    }
}
