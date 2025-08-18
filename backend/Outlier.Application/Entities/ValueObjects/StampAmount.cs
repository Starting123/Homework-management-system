using Vogen;

namespace Outlier.Application.Entities.ValueObjects;

[ValueObject(typeof(int), conversions: Conversions.EfCoreValueConverter)]
public readonly partial struct StampAmount
{
    private static Validation Validate(int value) =>
        value >= 0 ? Validation.Ok : Validation.Invalid("StampAmount must be greater than or equal to 0.");

    public static StampAmount Zero => From(0);

    public static StampAmount operator +(StampAmount left, StampAmount right) =>
        From(left.Value + right.Value);

    public static StampAmount operator -(StampAmount left, StampAmount right) =>
        From(left.Value - right.Value);
}