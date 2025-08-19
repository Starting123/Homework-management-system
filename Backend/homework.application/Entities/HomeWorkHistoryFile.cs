using System.ComponentModel.DataAnnotations;

namespace homework.application.Entities;

public class HomeWorkHistoryFile
{
    public Guid Id { get; set; }
    public Guid HomeWorkHistoryId { get; set; }
    
    // File information
    [Required]
    [StringLength(255)]
    public string FileName { get; set; } = string.Empty;
    
    [StringLength(100)]
    public string? FileType { get; set; }
    
    public long FileSize { get; set; }
    
    // File categorization
    public FileCategory Category { get; set; }
    
    // File path/storage
    [StringLength(500)]
    public string FilePath { get; set; } = string.Empty;
    
    // Metadata
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public bool IsActive { get; set; } = true;
    
    // Navigation properties
    public virtual HomeWorkHistory HomeWorkHistory { get; set; }
    
    public HomeWorkHistoryFile()
    {
        Id = Guid.NewGuid();
        CreatedAt = DateTime.UtcNow;
        IsActive = true;
    }
    
    public HomeWorkHistoryFile(string fileName, string fileType, long fileSize, FileCategory category, string filePath)
    {
        Id = Guid.NewGuid();
        FileName = fileName;
        FileType = fileType;
        FileSize = fileSize;
        Category = category;
        FilePath = filePath;
        CreatedAt = DateTime.UtcNow;
        IsActive = true;
    }
    
    public static HomeWorkHistoryFile CreateImageFile(string fileName, string fileType, long fileSize, string filePath)
    {
        return new HomeWorkHistoryFile(fileName, fileType, fileSize, FileCategory.Image, filePath);
    }
    
    public static HomeWorkHistoryFile CreateAudioFile(string fileName, string fileType, long fileSize, string filePath)
    {
        return new HomeWorkHistoryFile(fileName, fileType, fileSize, FileCategory.Audio, filePath);
    }
    
    public static HomeWorkHistoryFile CreateVideoFile(string fileName, string fileType, long fileSize, string filePath)
    {
        return new HomeWorkHistoryFile(fileName, fileType, fileSize, FileCategory.Video, filePath);
    }
    
    public static HomeWorkHistoryFile CreateDocumentFile(string fileName, string fileType, long fileSize, string filePath)
    {
        return new HomeWorkHistoryFile(fileName, fileType, fileSize, FileCategory.Document, filePath);
    }
}

public enum FileCategory
{
    Image = 0,
    Audio = 1,
    Video = 2,
    Document = 3,
    Other = 4
}
