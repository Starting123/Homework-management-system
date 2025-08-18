using Vogen;

namespace Outlier.Application.Entities;

public class LineStatus
{
    public const string Success = "Success";
    public const string Failed = "Failed";
    public const string Pending = "Pending";
}

[ValueObject(typeof(Guid), Conversions.EfCoreValueConverter)]
public partial struct WinnerId
{
    private static Validation Validate(Guid value) =>
        value != Guid.Empty ? Validation.Ok : Validation.Invalid("WinnerId cannot be an empty GUID.");
}

public class M_Winner : AuditInfoEntity<WinnerId>
{
    public override WinnerId Id { get; protected init; }

    public UserId UserId { get; private set; }

    public bool? IsConfirmedDuo { get; private set; }

    public bool? IsConfirmedGroup { get; private set; }

    public string? TypeWinner { get; private set; }

    public string SendLineStatus { get; private set; }

    public virtual User User { get; private set; }
    public AuditInfo AuditInfo { get; set; }

    public M_Winner(UserId userId, string typeWinner)
    {
        Id = WinnerId.From(Guid.NewGuid());
        UserId = userId;
        SendLineStatus = "Pending";
        AuditInfo = new AuditInfo("System", DateTimeOffset.UtcNow);
        TypeWinner = typeWinner;
    }

    public void ConfirmDuo()
    {
        IsConfirmedDuo = true;
    }

    public void ConfirmGroup()
    {
        IsConfirmedGroup = true;
    }

    public void UpdateTypeWinner(string typeWinner)
    {
        TypeWinner = typeWinner;
    }

    public void UpdateLineStatus(string status)
    {
        if (AuditInfo == null)
        {
            AuditInfo = new AuditInfo("System", DateTimeOffset.UtcNow);
        }

        SendLineStatus = status;
    }
}