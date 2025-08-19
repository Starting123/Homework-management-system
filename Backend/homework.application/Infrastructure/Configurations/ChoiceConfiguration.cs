using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using homework.application.Entities;

namespace homework.application.Infrastructure.Configurations;

public class ChoiceConfiguration : IEntityTypeConfiguration<Choice>
{
    public void Configure(EntityTypeBuilder<Choice> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.Sequence)
            .IsRequired();

        builder.Property(x => x.HomeWorkId)
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.Property(x => x.IsActive)
            .IsRequired();

        builder.Property(x => x.IsCorrect)
            .IsRequired();

        builder.HasOne(x => x.HomeWork)
            .WithMany(x => x.Choices)
            .HasForeignKey(x => x.HomeWorkId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => x.HomeWorkId);
        
        builder.HasIndex(x => new { x.HomeWorkId, x.Sequence })
            .IsUnique();
    }
}
