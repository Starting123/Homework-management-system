using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using homework.application.Entities;

namespace homework.application.Infrastructure.Configurations;

public class NotificationConfiguration : IEntityTypeConfiguration<Notification>
{
    public void Configure(EntityTypeBuilder<Notification> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();

        // Required properties
        builder.Property(x => x.UserId)
            .IsRequired();

        builder.Property(x => x.Type)
            .IsRequired();

        builder.Property(x => x.Priority)
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.Property(x => x.IsActive)
            .IsRequired();

        // Optional properties
        builder.Property(x => x.Message)
            .HasMaxLength(1000);

        builder.Property(x => x.Title)
            .HasMaxLength(200);

        builder.Property(x => x.CodeRef)
            .HasMaxLength(50);

        builder.Property(x => x.RelatedEntityId)
            .HasMaxLength(50);

        builder.Property(x => x.RelatedEntityType)
            .HasMaxLength(50);

        // Relationships
        builder.HasOne(x => x.User)
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Sender)
            .WithMany()
            .HasForeignKey(x => x.SenderId)
            .OnDelete(DeleteBehavior.SetNull);

        // Indexes for performance
        builder.HasIndex(x => x.UserId);
        builder.HasIndex(x => x.SenderId);
        builder.HasIndex(x => x.Type);
        builder.HasIndex(x => x.Priority);
        builder.HasIndex(x => x.CreatedAt);
        builder.HasIndex(x => x.IsRead);
        builder.HasIndex(x => x.IsActive);
        builder.HasIndex(x => x.CodeRef);
        
        // Composite indexes
        builder.HasIndex(x => new { x.UserId, x.IsRead });
        builder.HasIndex(x => new { x.UserId, x.Type });
        builder.HasIndex(x => new { x.UserId, x.CreatedAt });
    }
}
