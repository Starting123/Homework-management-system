using Vogen;

namespace Outlier.Application.Entities;

[ValueObject(typeof(Guid), Conversions.EfCoreValueConverter)]
public partial struct AdminId
{
    private static Validation Validate(Guid value) =>
        value != Guid.Empty ? Validation.Ok : Validation.Invalid("AdminId cannot be an empty GUID.");
}

public class Admin : AuditInfoEntity<AdminId>
{
    public override AdminId Id { get; protected init; }

    public string Username { get; private set; }

    public string PasswordHash { get; private set; }

    public string Salt { get; private set; }

    public string? RefreshToken { get; private set; }

    public DateTimeOffset? ExpireAt { get; private set; }

    public Admin(
        string username,
        string passwordHash,
        string salt)
    {
        this.Id = AdminId.From(Guid.NewGuid());
        this.Username = username;
        this.PasswordHash = passwordHash;
        this.Salt = salt;
    }

    public void UpdateRefreshToken(
        string refreshToken,
        DateTimeOffset expireAt)
    {
        this.RefreshToken = refreshToken;
        this.ExpireAt = expireAt;
    }

    public void ClearToken()
    {
        this.RefreshToken = null;
        this.ExpireAt = null;
    }
}