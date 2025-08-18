using System.ComponentModel.DataAnnotations;

namespace homework.application.Entities;

public class User
{
    public Guid Id { get; set; }

    [Required]
    [StringLength(100)]
    public string LineUserId { get; set; } = string.Empty;

    [Required]
    [StringLength(200)]
    public string LineDisplayName { get; set; } = string.Empty;

    [Required]
    [StringLength(500)]
    public string LinePictureUrl { get; set; } = string.Empty;

    [StringLength(100)]
    public string? LineId { get; set; }

    [StringLength(100)]
    public string? FirstName { get; set; }

    [StringLength(100)]
    public string? LastName { get; set; }

    [StringLength(100)]
    public string? Nickname { get; set; }

    [StringLength(50)]
    public string? Role { get; set; } = "Student";

    [StringLength(50)]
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
        string? code = null)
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
        return new User(id, lineUserId, lineDisplayName, linePictureUrl, code);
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