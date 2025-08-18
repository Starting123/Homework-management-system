using Vogen;
using Outlier.Application.Common.Enumerations;

namespace Outlier.Application.Entities;

[ValueObject(typeof(Guid), Conversions.EfCoreValueConverter)]
public partial struct RemarkId
{
    private static Validation Validate(Guid value) =>
        value != Guid.Empty ? Validation.Ok : Validation.Invalid("RemarkId cannot be an empty GUID.");
}

public class Remark : AuditInfoEntity<RemarkId>
{
    public override RemarkId Id { get; protected init; }

    public int No { get; private set; }

    public string Name { get; private set; }

    public Status Status { get; private set; }
}