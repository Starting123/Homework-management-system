
namespace homework.application.Entities;

public class User
{
    public Guid Id { get; set; }

    public string LineUserId { get; set; } = string.Empty;

    public string LineDisplayName { get; set; } = string.Empty;

    public string LinePictureUrl { get; set; } = string.Empty;

    public string? LineId { get; set; }

    public string? FirstName { get; set; }

    public string? LastName { get; set; }

    public string? Nickname { get; set; }

    public string? Role { get; set; } = "Student";

    public string? Code { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public User()
    {
        Id = Guid.NewGuid();
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public User(
        Guid id,
        string lineUserId,
        string lineDisplayName,
        string linePictureUrl,
        string? lineId = null,
        string? firstName = null,
        string? lastName = null,
        string? role = null,
        string code )
    {
        Id = id;
        LineUserId = lineUserId;
        LineDisplayName = lineDisplayName;
        LinePictureUrl = linePictureUrl;
        LineId = lineId;
        FirstName = firstName;
        LastName = lastName;
        Code = code;
        Role = role;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public static User Create(
        Guid id,
        string lineUserId,
        string lineDisplayName,
        string linePictureUrl,
        string code)
    {
        return new User(id, lineUserId, lineDisplayName, linePictureUrl, null, null, null, null, code);
    }

    public void Update(
        string? firstName = null,
        string? lastName = null,
        string? role = null,
        string? code = null)
    {
        if (firstName != null) FirstName = firstName;
        if (lastName != null) LastName = lastName;
        if (role != null) Role = role;
        UpdatedAt = DateTime.UtcNow;
    }
}