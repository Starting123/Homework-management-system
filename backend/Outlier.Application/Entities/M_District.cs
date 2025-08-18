using Vogen;

namespace Outlier.Application.Entities;

[ValueObject(typeof(Guid), Conversions.EfCoreValueConverter)]
public partial struct DistrictId
{
    private static Validation Validate(Guid value) =>
        value != Guid.Empty ? Validation.Ok : Validation.Invalid("DistrictId cannot be an empty GUID.");
}

public class District : AuditInfoEntity<DistrictId>
{
    public override DistrictId Id { get; protected init; }

    public ProvinceId ProvinceId { get; }

    public string NameTh { get; }

    public string NameEn { get; }

    public virtual Province Province { get; }
}