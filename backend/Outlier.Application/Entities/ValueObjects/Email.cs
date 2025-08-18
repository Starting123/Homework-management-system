using System.Text.RegularExpressions;
using Vogen;

namespace Outlier.Application.Entities.ValueObjects;

[ValueObject(typeof(string), conversions: Conversions.EfCoreValueConverter)]
public partial struct Email
{
    private static Validation Validate(string value) =>
        Regex.IsMatch(value, @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$")
        ? Validation.Ok
        : Validation.Invalid("Email address format is invalid.");
}