using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using homework.application.Entities;

namespace homework.application.Infrastructure.Configurations;

public class HomeWorkHistoryConfiguration : IEntityTypeConfiguration<HomeWorkHistory>
{
    public void Configure(EntityTypeBuilder<HomeWorkHistory> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();

        // Required properties
        builder.Property(x => x.HomeWorkId)
            .IsRequired();

        builder.Property(x => x.UserId)
            .IsRequired();

        builder.Property(x => x.Status)
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.Property(x => x.IsActive)
            .IsRequired();

        // Optional properties
        builder.Property(x => x.Answer)
            .HasMaxLength(2000);

        // Relationships
        builder.HasOne(x => x.HomeWork)
            .WithMany()
            .HasForeignKey(x => x.HomeWorkId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.User)
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.SelectedChoice)
            .WithMany()
            .HasForeignKey(x => x.SelectedChoiceId)
            .OnDelete(DeleteBehavior.SetNull);

        // Indexes for performance
        builder.HasIndex(x => x.HomeWorkId);
        builder.HasIndex(x => x.UserId);
        builder.HasIndex(x => x.Status);
        builder.HasIndex(x => x.CreatedAt);
        
        // Composite index for unique user submission per homework
        builder.HasIndex(x => new { x.HomeWorkId, x.UserId })
            .IsUnique();
    }
}
