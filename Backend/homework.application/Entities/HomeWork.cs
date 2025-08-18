using System.ComponentModel.DataAnnotations;

namespace homework.application.Entities;

public class HomeWork
{
    public Guid Id { get; set; }

    [Required]
    [StringLength(200)]
    public string Name { get; set; } = string.Empty;

    public int Sequence { get; set; }

    public Guid SubjectId { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public bool IsActive { get; set; } = true;

    public virtual Subject Subject { get; set; }
    public virtual ICollection<HomeWorkFiles> HomeWorkFiles { get; set; } = new List<HomeWorkFiles>();

    public HomeWork()
    {
        Id = Guid.NewGuid();
        CreatedAt = DateTime.UtcNow;
        IsActive = true;
    }

    public HomeWork(Guid id, string name, int sequence, Guid subjectId)
    {
        Id = id;
        Name = name;
        Sequence = sequence;
        SubjectId = subjectId;
        CreatedAt = DateTime.UtcNow;
        IsActive = true;
    }
}