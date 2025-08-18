using System.ComponentModel.DataAnnotations;

namespace homework.application.Entities;

public class HomeWorkFiles
{
    public Guid Id { get; set; }

    [Required]
    [StringLength(255)]
    public string FileName { get; set; } = string.Empty;

    [StringLength(500)]
    public string? FilePath { get; set; }

    [StringLength(100)]
    public string? FileType { get; set; }

    public long FileSize { get; set; }

    public Guid HomeWorkId { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public bool IsActive { get; set; } = true;

    // Navigation property
    public virtual HomeWork HomeWork { get; set; }

    public HomeWorkFiles()
    {
        Id = Guid.NewGuid();
        CreatedAt = DateTime.UtcNow;
        IsActive = true;
    }
}