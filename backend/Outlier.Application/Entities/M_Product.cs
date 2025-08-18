using Vogen;
using Outlier.Application.Common.Enumerations;

namespace Outlier.Application.Entities;

[ValueObject(typeof(Guid), Conversions.EfCoreValueConverter)]
public partial struct ProductId
{
    private static Validation Validate(Guid value) =>
        value != Guid.Empty ? Validation.Ok : Validation.Invalid("ProductId cannot be an empty GUID.");
}

public class Product : AuditInfoEntity<ProductId>
{
    public override ProductId Id { get; protected init; }

    public int No { get; private set; }

    public string Name { get; private set; }

    public decimal? Price { get; private set; }

    public bool IsLiquidFormula { get; private set; }

    public bool IsSpecial { get; private set; }

    public Status Status { get; private set; }
}