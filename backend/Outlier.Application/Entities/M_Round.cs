namespace Outlier.Application.Entities;

using Vogen;

[ValueObject(typeof(Guid), Conversions.EfCoreValueConverter)]
public partial struct RoundId
{
    private static Validation Validate(Guid value) =>
        value != Guid.Empty ? Validation.Ok : Validation.Invalid("RoundId cannot be an empty GUID.");
}

public class M_Round
{
    public RoundId Id { get; protected init; }

    public string RoundName { get; private set; }

    public DateTime StartDate { get; private set; }

    public DateTime EndDate { get; private set; }

}