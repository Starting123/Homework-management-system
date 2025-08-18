using Outlier.Application.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Outlier.Application.Infrastructure.Configurations;

internal static class ConfigurationHelpers
{
    public static void OwnsAuditableEntity<TEntity>(this EntityTypeBuilder<TEntity> builder)
        where TEntity : class, IAuditInfo
    {
        builder.OwnsOne(e => e.AuditInfo, builderAction =>
        {
            builderAction.Property(a => a.CreatedBy)
                         .HasColumnName(nameof(AuditInfo.CreatedBy));
            builderAction.Property(a => a.CreatedAt)
                         .HasColumnName(nameof(AuditInfo.CreatedAt));
            builderAction.Property(a => a.UpdatedBy)
                         .HasColumnName(nameof(AuditInfo.UpdatedBy));
            builderAction.Property(a => a.UpdatedAt)
                         .HasColumnName(nameof(AuditInfo.UpdatedAt));
        });
    }
}