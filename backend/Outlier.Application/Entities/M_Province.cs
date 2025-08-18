using Vogen;

namespace Outlier.Application.Entities;

[ValueObject(typeof(Guid), Conversions.EfCoreValueConverter)]
public partial struct ProvinceId
{
    private static Validation Validate(Guid value) =>
        value != Guid.Empty ? Validation.Ok : Validation.Invalid("ProvinceId cannot be an empty GUID.");
}

public class Province : AuditInfoEntity<ProvinceId>
{
    public override ProvinceId Id { get; protected init; }

    public string NameTh { get; }

    public string NameEn { get; }
}