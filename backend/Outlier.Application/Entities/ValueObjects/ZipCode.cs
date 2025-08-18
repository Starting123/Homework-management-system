using System.Text.RegularExpressions;
using Vogen;

namespace Outlier.Application.Entities.ValueObjects;

[ValueObject(typeof(string), conversions: Conversions.EfCoreValueConverter)]
public partial struct ZipCode
{
    private static Validation Validate(string value) =>
        Regex.IsMatch(value, @"^\d{5}$")
        ? Validation.Ok
        : Validation.Invalid("The zip code format is invalid.");
}