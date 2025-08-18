using Vogen;

namespace Outlier.Application.Entities;

[ValueObject(typeof(Guid), Conversions.EfCoreValueConverter)]
public partial struct StateId
{
    private static Validation Validate(Guid value) =>
        value != Guid.Empty ? Validation.Ok : Validation.Invalid("StateId is required.");
}

public class State : AuditInfoEntity<StateId>
{
    public override StateId Id { get; protected init; }

    public UserId UserId { get; }

    public string Value { get; }

    public string? Os { get; }

    public virtual User User { get; }

    public State(
        UserId userId,
        string value,
        string? os)
    {
        this.Id = StateId.From(Guid.NewGuid());
        this.UserId = userId;
        this.Value = value;
        this.Os = os;
    }
}