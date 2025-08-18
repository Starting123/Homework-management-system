using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using homework.application.Entities;

namespace homework.application.Infrastructure.Configurations;

public class BuddyConfiguration : IEntityTypeConfiguration<Buddy>
{
    public void Configure(EntityTypeBuilder<Buddy> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();

        builder.Property(x => x.UserId1)
            .IsRequired();

        builder.Property(x => x.UserId2)
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.Property(x => x.UpdatedAt)
            .IsRequired();

        builder.Property(x => x.CodeRef)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(x => x.CodeRef)
            .IsUnique();

        builder.HasOne(x => x.User1)
            .WithMany()
            .HasForeignKey(x => x.UserId1)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.User2)
            .WithMany()
            .HasForeignKey(x => x.UserId2)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
