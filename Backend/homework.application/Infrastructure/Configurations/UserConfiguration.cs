using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using homework.application.Entities;

namespace homework.application.Infrastructure.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();

        builder.Property(x => x.LineUserId)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.LineDisplayName)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.LinePictureUrl)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(x => x.FirstName)
            .HasMaxLength(100);

        builder.Property(x => x.LastName)
            .HasMaxLength(100);

        builder.Property(x => x.Nickname)
            .HasMaxLength(100);

        builder.Property(x => x.LineId)
            .HasMaxLength(100);

        builder.Property(x => x.Role)
            .HasMaxLength(50);

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.Property(x => x.UpdatedAt)
            .IsRequired();
    }
}
