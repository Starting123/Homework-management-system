using System.ComponentModel.DataAnnotations;

namespace homework.application.Entities;

public class Buddy
{
    [Key]
    public Guid Id { get; set; }
    public Guid UserId1 { get; set; }
    public Guid UserId2 { get; set; }

    public User User1 { get; set; }
    public User User2 { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public Buddy()
    {
        Id = Guid.NewGuid();
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public Buddy(Guid userId1, Guid userId2)
    {
        Id = Guid.NewGuid();
        UserId1 = userId1;
        UserId2 = userId2;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }
}