using Outlier.Application.Entities.ValueObjects;
using Vogen;

namespace Outlier.Application.Entities;

[ValueObject(typeof(Guid), Conversions.Default | Conversions.EfCoreValueConverter)]
public partial struct UserId
{
    private static Validation Validate(Guid value) =>
        value != Guid.Empty ? Validation.Ok : Validation.Invalid("UserId is required.");
}

[ValueObject(typeof(string), Conversions.EfCoreValueConverter)]
public partial struct LineUserId
{
    private static Validation Validate(string value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return Validation.Invalid("LineUserId is required.");
        }

        if (value.Length != 33)
        {
            return Validation.Invalid("LineUserId must be exactly 33 characters long.");
        }

        return Validation.Ok;
    }
}

public class User : AuditInfoEntity<UserId>
{
    public override UserId Id { get; protected init; }

    public LineUserId LineUserId { get; }

    public string? LineDisplayName { get; private set; }

    public string? LinePictureUrl { get; private set; }

    public string? FirstName { get; private set; }

    public string? LastName { get; private set; }

    public Tel? Tel { get; private set; }

    public string? Address { get; private set; }

    public ProvinceId? ProvinceId { get; private set; }

    public DistrictId? DistrictId { get; private set; }

    public SubDistrictId? SubDistrictId { get; private set; }

    public ZipCode? ZipCode { get; private set; }

    public bool Registered { get; private set; }

    public bool Active { get; private set; }

    public bool Cancelled { get; private set; }

    public bool Consent1 { get; private set; }

    public bool Consent2 { get; private set; }

    public int Points { get; private set; }

    public virtual Province Province { get; }

    public virtual District District { get; }

    public virtual SubDistrict SubDistrict { get; }

    public virtual Store Store { get; }
    public virtual ICollection<Receipt> Receipt { get; }
    public virtual M_Winner? Winner { get; }

    public User(LineUserId lineUserId)
    {
        this.Id = UserId.From(Guid.NewGuid());
        this.LineUserId = lineUserId;
        this.Points = 0;
    }

    public void Register(
        string? lineDisplayname,
        string? linePictureUrl,
        string firstName,
        string lastName,
        Tel tel,
        bool consent1,
        bool consent2)
    {
        this.LineDisplayName = lineDisplayname;
        this.LinePictureUrl = linePictureUrl;
        this.FirstName = firstName;
        this.LastName = lastName;
        this.Tel = tel;
        this.Consent1 = consent1;
        this.Consent2 = consent2;
        this.Registered = true;
        this.Active = true;
        this.Cancelled = false;
    }

    public void Update(Tel tel)
    {
        this.Tel = tel;
    }

    public void UpdatePoint(int points)
    {
        this.Points += points;

    }

    public void UpdateAddress(
        string firstName,
        string lastName,
        Tel tel,
        string? address,
        ProvinceId? provinceId,
        DistrictId? districtId,
        SubDistrictId? subDistrictId,
        ZipCode? zipCode)
    {
        this.FirstName = firstName;
        this.LastName = lastName;
        this.Tel = tel;
        this.Address = address;
        this.ProvinceId = provinceId;
        this.DistrictId = districtId;
        this.SubDistrictId = subDistrictId;
        this.ZipCode = zipCode;
    }

    public void UpdateLine(
        string? lineDisplayName,
        string? linePictureUrl)
    {
        this.LineDisplayName = lineDisplayName;
        this.LinePictureUrl = linePictureUrl;
    }

    public void Cancel()
    {
        this.LineDisplayName = null;
        this.LinePictureUrl = null;
        this.FirstName = null;
        this.LastName = null;
        this.Tel = null;
        this.Address = null;
        this.ProvinceId = null;
        this.DistrictId = null;
        this.SubDistrictId = null;
        this.ZipCode = null;
        this.Registered = false;
        this.Active = false;
        this.Cancelled = true;
        this.Consent1 = false;
        this.Consent2 = false;
        this.Points = 0;
    }

    public void BurnPoint(int point)
    {
        this.Points = 0;
    }

    public void EarnPoint(int point)
    {
        this.Points = this.Points + point;
    }
}