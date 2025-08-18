using Outlier.Application.Entities.ValueObjects;
using Vogen;

namespace Outlier.Application.Entities;

[ValueObject(typeof(Guid), Conversions.EfCoreValueConverter)]
public partial struct SubDistrictId
{
    private static Validation Validate(Guid value) =>
        value != Guid.Empty ? Validation.Ok : Validation.Invalid("SubDistrictId cannot be an empty GUID.");
}

public class SubDistrict : AuditInfoEntity<SubDistrictId>
{
    public override SubDistrictId Id { get; protected init; }

    public DistrictId DistrictId { get; }

    public string NameTh { get; }

    public string NameEn { get; }

    public ZipCode ZipCode { get; }

    public virtual District District { get; }
}