using Vogen;

namespace Outlier.Application.Entities;

[ValueObject(typeof(Guid), Conversions.EfCoreValueConverter)]
public partial struct PageViewId
{
    private static Validation Validate(Guid value) =>
        value != Guid.Empty ? Validation.Ok : Validation.Invalid("PageViewId cannot be an empty GUID.");
}

public class PageView : AuditInfoEntity<PageViewId>
{
    public override PageViewId Id { get; protected init; }

    public UserId? UserId { get; }

    public string Path { get; }

    public virtual User User { get; }

    public PageView(
        UserId? userId,
        string path)
    {
        this.Id = PageViewId.From(Guid.NewGuid());
        this.UserId = userId;
        this.Path = path;
    }
}