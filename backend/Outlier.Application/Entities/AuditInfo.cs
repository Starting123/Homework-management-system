using Codehard.Common.DomainModel;

namespace Outlier.Application.Entities;

public abstract class AuditInfoEntity<TKey> : Entity<TKey>, IAuditInfo where TKey : struct
{
    public virtual AuditInfo AuditInfo { get; set; }
}

public interface IAuditInfo
{
    public AuditInfo AuditInfo { get; set; }
}

public class AuditInfo
{
    public string CreatedBy { get; }

    public DateTimeOffset CreatedAt { get; }

    public string? UpdatedBy { get; private set; }

    public DateTimeOffset? UpdatedAt { get; private set; }

    public AuditInfo(
        string createdBy,
        DateTimeOffset createdAt)
    {
        this.CreatedBy = createdBy;
        this.CreatedAt = createdAt;
    }

    public void Update(
        string updatedBy,
        DateTimeOffset updatedAt)
    {
        this.UpdatedBy = updatedBy;
        this.UpdatedAt = updatedAt;
    }
}