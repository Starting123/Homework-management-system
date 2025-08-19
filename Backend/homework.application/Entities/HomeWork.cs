using System.ComponentModel.DataAnnotations;

namespace homework.application.Entities;

public class HomeWork
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }

    public int Sequence { get; set; }

    public string? Answer { get; set; }

    public Guid SubjectId { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public virtual Subject Subject { get; set; }
    public virtual ICollection<HomeWorkFiles>? HomeWorkFiles { get; set; }
    public virtual ICollection<Choice>? Choices { get; set; }

    public bool IsUploadMp3 { get; set; } = false;
    public bool IsUploadImage { get; set; } = false;
    public bool IsUploadVideo { get; set; } = false;
    public bool IsAnswer { get; set; } = false;
    public bool IsChoice { get; set; } = false;
    public bool IsActive { get; set; } = true;

    public HomeWork()
    {
        Id = Guid.NewGuid();
        CreatedAt = DateTime.UtcNow;
        IsActive = true;
    }

    public HomeWork(Guid id, string name, string? description, int sequence, Guid subjectId, bool isUploadMp3, bool isUploadImage, bool isUploadVideo, bool isAnswer, bool isChoice)
    {
        Id = id;
        Name = name;
        Description = description;
        Sequence = sequence;
        SubjectId = subjectId;
        CreatedAt = DateTime.UtcNow;
        IsUploadMp3 = isUploadMp3;
        IsUploadImage = isUploadImage;
        IsUploadVideo = isUploadVideo;
        IsAnswer = isAnswer;
        IsChoice = isChoice;
        IsActive = true;
    }

    public void Update(string name, string? description, Guid subjectId, int sequence, bool isUploadMp3, bool isUploadImage, bool isUploadVideo, bool isAnswer, bool isChoice)
    {
        Name = name;
        Description = description;
        Sequence = sequence;
        SubjectId = subjectId;
        IsUploadMp3 = isUploadMp3;      
        IsUploadImage = isUploadImage;
        IsUploadVideo = isUploadVideo;
        IsAnswer = isAnswer;
        IsChoice = isChoice;
        UpdatedAt = DateTime.UtcNow;
    }
}