using System.Text.RegularExpressions;
using Vogen;

namespace Outlier.Application.Entities.ValueObjects;

[ValueObject(typeof(string), conversions: Conversions.EfCoreValueConverter)]
public partial struct Tel
{
    private static Validation Validate(string value) =>
        Regex.IsMatch(value, @"^(06|08|09)\d{8}$")
        ? Validation.Ok
        : Validation.Invalid("Telephone number format is invalid.");
}
