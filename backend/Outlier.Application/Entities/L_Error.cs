using Vogen;

namespace Outlier.Application.Entities;

[ValueObject(typeof(Guid), Conversions.EfCoreValueConverter)]
public partial struct ErrorId
{
    private static Validation Validate(Guid value) =>
        value != Guid.Empty ? Validation.Ok : Validation.Invalid("ErrorId cannot be an empty GUID.");
}

public enum ErrorSite
{
    Client,
    Server,
}

public class Error : AuditInfoEntity<ErrorId>
{
    public override ErrorId Id { get; protected init; }

    public UserId? UserId { get; init; }

    public ErrorSite Site { get; init; }

    public string Message { get; init; }

    public string? Stack { get; init; }

    public string? StatusCode { get; init; }

    public string? Path { get; init; }

    public string? Detail { get; init; }

    public virtual User User { get; }

    public Error(
        string message,
        string? stack,
        string? detail,
        ErrorSite site,
        UserId? userId)
    {
        this.Id = ErrorId.From(Guid.NewGuid());
        this.Message = message;
        this.Stack = stack;
        this.Detail = detail;
        this.Site = site;
        this.UserId = userId;
    }
}