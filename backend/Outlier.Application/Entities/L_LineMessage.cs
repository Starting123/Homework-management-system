using Vogen;

namespace Outlier.Application.Entities;

[ValueObject(typeof(Guid), Conversions.EfCoreValueConverter)]
public partial struct LineMessageId
{
    private static Validation Validate(Guid value) =>
        value != Guid.Empty ? Validation.Ok : Validation.Invalid("LineMessageId cannot be an empty GUID.");
}

public enum LineMessageStatus
{
    Pending,
    Success,
    Fail,
}

public class LineMessage : AuditInfoEntity<LineMessageId>
{
    public override LineMessageId Id { get; protected init; }

    public UserId UserId { get; }

    public LineUserId LineUserId { get; }

    public string Topic { get; }

    public string Detail { get; }

    public string IncomingMessage { get; }

    public LineMessageStatus Status { get; private set; }

    public virtual User? User { get; }

    public LineMessage(
        UserId userId,
        LineUserId lineUserId,
        string topic,
        string detail,
        string incomingMessage)
    {
        this.Id = LineMessageId.From(Guid.NewGuid());
        this.UserId = userId;
        this.LineUserId = lineUserId;
        this.Topic = topic;
        this.Detail = detail;
        this.IncomingMessage = incomingMessage;
        this.Status = LineMessageStatus.Pending;
    }

    public void Success()
    {
        this.Status = LineMessageStatus.Success;
    }

    public void Fail()
    {
        this.Status = LineMessageStatus.Fail;
    }
}