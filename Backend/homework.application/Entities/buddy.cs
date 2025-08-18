using System.ComponentModel.DataAnnotations;

namespace homework.application.Entities;

public class Buddy
{
    public Guid Id { get; set; }
    public Guid UserId1 { get; set; }
    public Guid UserId2 { get; set; }

    [Required]
    [StringLength(50)]
    public string CodeRef { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public virtual User User1 { get; set; }
    public virtual User User2 { get; set; }

    public Buddy()
    {
        Id = Guid.NewGuid();
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public static Buddy Create(Guid userId1, Guid userId2, string codeRef)
    {
        return new Buddy()
        {
            Id = Guid.NewGuid(),
            UserId1 = userId1,
            UserId2 = userId2,
            CodeRef = codeRef,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
    }
}