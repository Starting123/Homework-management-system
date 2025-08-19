using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace homework.application.Entities;

public class Choice
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Sequence { get; set; }
    public Guid HomeWorkId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsCorrect { get; set; } = false;
    public virtual HomeWork HomeWork { get; set; }

    public Choice()
    {
        Id = Guid.NewGuid();
        CreatedAt = DateTime.UtcNow;
        IsActive = true;
    }

    public static Choice Create(string name, int sequence, Guid homeWorkId, bool isCorrect = false)
    {
        return new Choice
        {
            Name = name,
            Sequence = sequence,
            HomeWorkId = homeWorkId,
            IsCorrect = isCorrect
        };
    }

    public void Update(string name, int sequence, bool isCorrect)
    {
        Name = name;
        Sequence = sequence;
        IsCorrect = isCorrect;
        UpdatedAt = DateTime.UtcNow;
    }

    public void MarkAsCorrect()
    {
        IsCorrect = true;
        UpdatedAt = DateTime.UtcNow;
    }

    public void MarkAsIncorrect()
    {
        IsCorrect = false;
        UpdatedAt = DateTime.UtcNow;
    }
}