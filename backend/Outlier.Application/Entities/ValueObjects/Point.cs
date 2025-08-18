using Vogen;

namespace Outlier.Application.Entities.ValueObjects;

[ValueObject(typeof(int), conversions: Conversions.EfCoreValueConverter)]
public readonly partial struct Point
{
    private static Validation Validate(int value) =>
        value >= 0 ? Validation.Ok : Validation.Invalid("Point must be greater than or equal to 0.");

    public static Point Zero => From(0);

    public static Point operator +(Point left, Point right) =>
        From(left.Value + right.Value);

    public static Point operator -(Point left, Point right) =>
        From(left.Value - right.Value);
}