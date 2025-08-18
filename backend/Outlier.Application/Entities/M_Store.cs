using Vogen;

namespace Outlier.Application.Entities;

[ValueObject(typeof(Guid), Conversions.EfCoreValueConverter)]
public partial struct StoreId
{
    private static Validation Validate(Guid value) =>
        value != Guid.Empty ? Validation.Ok : Validation.Invalid("StoreId cannot be an empty GUID.");
}

public class Store : AuditInfoEntity<StoreId>
{
    public override StoreId Id { get; protected init; }

    public int Sequence { get; }

    public string Name { get; }

    public string Code { get; }
}